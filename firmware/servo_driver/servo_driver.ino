#include <mcp_can.h>
#include <can_communication.h>
#include <Wire.h>
#include <Adafruit_PWMServoDriver.h>
#include "MPU6050.h"

#include "variables.h"

// CANデータフォーマット (2バイト)
// [0] = camH角度 (20-160), 255=スキップ
// [1] = bed角度  (60-150), 255=スキップ, 254=自動水平モード

void on_receive_can(uint16_t, const int8_t*, uint8_t);
void set_servo_angle(uint8_t ch, int deg);
void set_servo_pulse(uint8_t ch, double pulse_us);

Adafruit_PWMServoDriver pwm = Adafruit_PWMServoDriver(0x40);
MPU6050 mpu;

unsigned long long last_can_timestamp = 0;
bool bed_auto_level = false;
float bed_angle = Servo_Initial_Angle[1];

int16_t ax, ay, az, gx, gy, gz;

void setup() {
    Serial.begin(115200);

    Wire.begin();
    mpu.initialize();

    pwm.begin();
    pwm.setPWMFreq(PWM_Frequency);

    CanCom.begin(CAN_Self_Address, CAN_Speed);
    CanCom.setReceiveFilter(true);
    CanCom.onReceive(on_receive_can);

    for (int i = 0; i < 2; i++) {
        set_servo_angle(i, Servo_Initial_Angle[i]);
    }
    bed_angle = Servo_Initial_Angle[1];

    Serial.println("Ready - servo driver on Ratel");
    Serial.print("CAN address: ");
    Serial.println(CAN_Self_Address, DEC);
}

void loop() {
    CanCom.tasks();

    unsigned long long now = millis();

    // CAN信号が1秒途切れたら初期角度へ
    if (now - last_can_timestamp > 1000 && last_can_timestamp != 0) {
        bed_auto_level = false;
        set_servo_angle(0, Servo_Initial_Angle[0]);
        set_servo_angle(1, Servo_Initial_Angle[1]);
        bed_angle = Servo_Initial_Angle[1];
    }

    // ベッド自動水平制御
    if (bed_auto_level) {
        mpu.getMotion6(&ax, &ay, &az, &gx, &gy, &gz);
        float accelY = ay / 16384.0;
        float accelZ = az / 16384.0;
        float target = 90.0 - 2.0 * atan2(-accelY, accelZ) * 180.0 / PI;
        target = constrain(target, Servo_Min_Angle[1], Servo_Max_Angle[1]);

        if (bed_angle > target + 1) bed_angle -= 1;
        else if (bed_angle < target - 1) bed_angle += 1;

        set_servo_angle(1, (int)bed_angle);
        delay(10);
    }
}

void on_receive_can(uint16_t std_id, const int8_t* data, uint8_t len) {
    last_can_timestamp = millis();
    uint8_t msg_type = CanCommunication::getDataTypeFromStdId(std_id);

    if (msg_type != CAN_DATA_TYPE_COMMAND || len < 2) return;

    uint8_t camH = (uint8_t)data[0];
    uint8_t bed  = (uint8_t)data[1];

    // camH
    if (camH != 255) {
        int angle = constrain(camH, Servo_Min_Angle[0], Servo_Max_Angle[0]);
        set_servo_angle(0, angle);
        Serial.print("camH: "); Serial.println(angle);
    }

    // bed
    if (bed == 254) {
        bed_auto_level = true;
        Serial.println("bed: auto-level ON");
    } else if (bed != 255) {
        bed_auto_level = false;
        int angle = constrain(bed, Servo_Min_Angle[1], Servo_Max_Angle[1]);
        bed_angle = angle;
        set_servo_angle(1, angle);
        Serial.print("bed: "); Serial.println(angle);
    }
}

void set_servo_angle(uint8_t ch, int deg) {
    deg = constrain(deg, Servo_Min_Angle[ch], Servo_Max_Angle[ch]);
    double width = Servo_Max_Pulse_Width[ch] - Servo_Min_Pulse_Width[ch];
    double range  = Servo_Max_Angle[ch] - Servo_Min_Angle[ch];
    double pulse  = ((double)(deg - Servo_Min_Angle[ch]) / range) * width + Servo_Min_Pulse_Width[ch];
    set_servo_pulse(ch, pulse);
}

void set_servo_pulse(uint8_t ch, double pulse_us) {
    double period_us = 1000000.0 / PWM_Frequency;
    double tick      = period_us / 4096.0;
    double count     = pulse_us / tick;
    pwm.setPWM(ch, 0, (int)count);
}
