const int CAN_Speed = CAN_250KBPS;
const int PWM_Frequency = 50;       // Hz
const uint8_t CAN_Self_Address = 2; // MotorDriver=1, ServoDriver=2

// パルス幅 (マイクロ秒)
const double Servo_Max_Pulse_Width[] = { 2500, 2500 };
const double Servo_Min_Pulse_Width[] = { 500,  500  };

// 可動域
const int Servo_Min_Angle[] = { 20, 60  }; // [0]=camH, [1]=bed
const int Servo_Max_Angle[] = { 160, 150 };
const int Servo_Initial_Angle[] = { 90, 90 };
