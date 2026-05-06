using UnityEngine;

namespace Parking.Runtime.Game
{
	public class SceneAnimData : ScriptableObject
	{
		[Header("Role")]
		[SerializeField]
		[JFAECFBPFKE("小人出生间隔时间", null, 0.5f)]
		private float m_RoleStartInterval;

		[SerializeField]
		[JFAECFBPFKE("小人在出生动画移动速度", null, 0.5f)]
		private float m_RoleMoveWhenBornSpeed;

		[SerializeField]
		[JFAECFBPFKE("小人队列中移动速度", null, 0.5f)]
		private float m_RoleMoveOnQueueSpeed;

		[SerializeField]
		[JFAECFBPFKE("小人上车移动速度", null, 0.5f)]
		private float m_RoleMoveToCarSpeed;

		[SerializeField]
		[JFAECFBPFKE("小人旋转速度", null, 0.5f)]
		private float m_RoleRotateSpeed;

		[SerializeField]
		[JFAECFBPFKE("小人在队列中的大小", null, 0.5f)]
		private Vector3 m_ScalingOfRoleInQueue;

		[SerializeField]
		[JFAECFBPFKE("小人在座位上的大小", null, 0.5f)]
		private Vector3 m_ScalingOfRoleInSeat;

		[SerializeField]
		[JFAECFBPFKE("小人上VIP车辆的间隔", null, 0.5f)]
		private float m_RoleBoardingVipInterval;

		[SerializeField]
		[JFAECFBPFKE("小人换色动画次数", null, 0.5f)]
		private int m_RoleRefreshTimes;

		[SerializeField]
		[JFAECFBPFKE("小人换色间隔", null, 0.5f)]
		private float m_RoleRefreshInterval;

		[SerializeField]
		[JFAECFBPFKE("小人换色动画时长", null, 0.5f)]
		private float m_RoleRefreshAnimTime;

		[SerializeField]
		[JFAECFBPFKE("小车去停车场速度", null, 0.5f)]
		[Header("Vehicle")]
		private float m_VehicleToParkingSpeed;

		[Header("Vehicle")]
		[SerializeField]
		[JFAECFBPFKE("小车离开停车场速度", null, 0.5f)]
		private float m_VehicleLeaveParkingSpeed;

		[Header("Vehicle")]
		[SerializeField]
		[JFAECFBPFKE("小车离开停车场速度修正", null, 0.5f)]
		private float m_VehicleLeaveParkingSpeedCorrection;

		[SerializeField]
		[JFAECFBPFKE("Vip停车场淡出时间", null, 0.5f)]
		private float m_ParkingVipHieTime;

		[SerializeField]
		[JFAECFBPFKE("Vip停车场淡出曲线", null, 0.5f)]
		private AnimationCurve m_ParkingVipHideCurve;

		[SerializeField]
		[JFAECFBPFKE("小车旋转速度", null, 0.5f)]
		private float m_VehicleRotateSpeed;

		[SerializeField]
		[JFAECFBPFKE("小车碰撞初速度", null, 0.5f)]
		private float m_VehicleHintSpeedV0;

		[SerializeField]
		[JFAECFBPFKE("小车碰撞加速度", null, 0.5f)]
		private float m_VehicleHintSpeedA;

		[SerializeField]
		[JFAECFBPFKE("小车碰撞曲线", null, 0.5f)]
		private AnimationCurve m_VehicleToHintCurve;

		[SerializeField]
		[JFAECFBPFKE("小车碰撞等待时长", null, 0.5f)]
		private float m_VehicleToHintDelay;

		[SerializeField]
		[JFAECFBPFKE("小车反弹时间倍数", null, 0.5f)]
		private float m_VehicleTimeHintBack;

		[SerializeField]
		[JFAECFBPFKE("小车反弹曲线", null, 0.5f)]
		private AnimationCurve m_VehicleBackCurve;

		[SerializeField]
		[JFAECFBPFKE("小车换色次数", null, 0.5f)]
		private int m_VehicleRefreshTimes;

		[SerializeField]
		[JFAECFBPFKE("小车换色间隔", null, 0.5f)]
		private float m_VehicleRefreshInterval;

		[SerializeField]
		[JFAECFBPFKE("盲盒车换色次数", null, 0.5f)]
		private int m_BlindVehicleRefreshTimes;

		[SerializeField]
		[JFAECFBPFKE("盲盒车换色间隔", null, 0.5f)]
		private float m_BlindVehicleRefreshInterval;

		[SerializeField]
		[JFAECFBPFKE("盲盒车动画延时", null, 0.5f)]
		private int m_BlindVehicleRefreshAnimStart;

		[SerializeField]
		[JFAECFBPFKE("盲盒车特效存在时间", null, 0.5f)]
		private float m_BlindVehicleRefreshEndTime;

		[SerializeField]
		[JFAECFBPFKE("小车换色动画时长", null, 0.5f)]
		private float m_VehicleRefreshAnimTime;

		[SerializeField]
		[JFAECFBPFKE("小车在车位的大小", null, 0.5f)]
		private float m_VehicleParkingScale;

		[Header("Garage")]
		[SerializeField]
		[JFAECFBPFKE("地下车库出生缩放", null, 0.5f)]
		private Vector3 m_GarageBornScale;

		[SerializeField]
		[JFAECFBPFKE("车辆长度, 勿动", null, 0.5f)]
		private float[] m_VehicleLengthArr;

		[Header("Helicopter")]
		[SerializeField]
		[JFAECFBPFKE("直升机移动速度", null, 0.5f)]
		private float m_HelicopterMoveSpeed;

		[Header("Helicopter")]
		[SerializeField]
		[JFAECFBPFKE("直升机旋转速度", null, 0.5f)]
		private float m_HelicopterRotateSpeed;

		[SerializeField]
		[JFAECFBPFKE("直升机飞行高度", null, 0.5f)]
		private float m_HelicopterMoveHeight;

		[SerializeField]
		[JFAECFBPFKE("直升机旋转时长", null, 0.5f)]
		private float m_HelicopterRotateTime;

		[SerializeField]
		[JFAECFBPFKE("Emoji刷新间隔最小值（毫秒）", null, 0.5f)]
		[Header("Emoji")]
		private int m_EmojiRefreshIntervalMin;

		[SerializeField]
		[JFAECFBPFKE("Emoji刷新间隔最大值（毫秒）", null, 0.5f)]
		private int m_EmojiRefreshIntervalMax;

		[Header("Effect")]
		[SerializeField]
		[JFAECFBPFKE("碰撞动画删除延时", null, 0.5f)]
		private float m_CollideEffDestroyDelay;

		[SerializeField]
		[JFAECFBPFKE("尾气动画删除延时", null, 0.5f)]
		private float m_ExhaustEffDestroyDelay;

		[SerializeField]
		[JFAECFBPFKE("红绿灯动画时长", null, 0.5f)]
		private float m_TrafficLightDelay;

		public float RoleStartInterval => 0f;

		public float RoleMoveWhenBornSpeed => 0f;

		public float RoleMoveOnQueueSpeed => 0f;

		public float RoleMoveToCarSpeed => 0f;

		public float RoleRotateSpeed => 0f;

		public Vector3 ScalingOfRoleInQueue => default(Vector3);

		public Vector3 ScalingOfRoleInSeat => default(Vector3);

		public float RoleBoardingVipInterval => 0f;

		public int RoleRefreshTimes => 0;

		public float RoleRefreshInterval => 0f;

		public float RoleRefreshAnimTime => 0f;

		public float VehicleToParkingSpeed => 0f;

		public float VehicleLeaveParkingSpeed => 0f;

		public float VehicleLeaveParkingSpeedCorrection => 0f;

		public float ParkingVipHieTime => 0f;

		public AnimationCurve ParkingVipHideCurve => null;

		public float VehicleRotateSpeed => 0f;

		public float VehicleHintSpeedV0 => 0f;

		public float VehicleHintSpeedA => 0f;

		public AnimationCurve VehicleToHintCurve => null;

		public float VehicleToHintDelay => 0f;

		public float VehicleTimeHintBack => 0f;

		public AnimationCurve VehicleBackCurve => null;

		public int VehicleRefreshTimes => 0;

		public float VehicleRefreshInterval => 0f;

		public int BlindVehicleRefreshTimes => 0;

		public float BlindVehicleRefreshInterval => 0f;

		public int BlindVehicleRefreshAnimStart => 0;

		public float BlindVehicleRefreshEndTime => 0f;

		public float VehicleRefreshAnimTime => 0f;

		public float VehicleParkingScale => 0f;

		public Vector3 GarageBornScale => default(Vector3);

		public float[] VehicleLengthArr => null;

		public float HelicopterMoveSpeed => 0f;

		public float HelicopterRotateSpeed => 0f;

		public float HelicopterMoveHeight => 0f;

		public float HelicopterRotateTime => 0f;

		public int EmojiRefreshIntervalMin => 0;

		public int EmojiRefreshIntervalMax => 0;

		public float CollideEffDestroyDelay => 0f;

		public float ExhaustEffDestroyDelay => 0f;

		public float TrafficLightDelay => 0f;
	}
}
