using System.Linq;
using UnityEngine;

// class used to interact with Input and others systems to translate inputs into actions
// so that we can have multiples inputs for same action in the future (and that just cleaner) 
// this class is fully encapsulating Input
public static class InputManager
{
	// TAP / CLICK
	private static Touch[] AllTouchs()
	{
		return Input.touches;
		// simulate click too later
	}

	public static Touch[] GetClickTaps()
	{
		return AllTouchs().Where(touch => touch.phase == TouchPhase.Began).ToArray();
	}

	public static Touch GetClickOneTap()
	{
		return GetClickTaps()[0];
	}
	
	public static Touch[] GetClickHolds()
	{
		return AllTouchs().Where(touch => touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved).ToArray();
	}
	
	public static Touch[] GetClickLifts()
	{
		return AllTouchs().Where(touch => touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled).ToArray();
	}

	// GYROSCOPE
	private static float accelerationAngleForMax = 90f;
	private static Quaternion gyroCalibration = Quaternion.identity;

	// enable gyro
	public static void EnableGyro(float angleForMax = 90f)
	{
		//EditGyro(angleForMax);
		Input.gyro.enabled = true;
	}

	public static void EditGyro(float angleForMax)
	{
		accelerationAngleForMax = angleForMax;
	}

	// sensibility : 1 = max 90°, 2 = max 45°, 3 = max 30°
	public static void SetGyroSensitivity(float sensitivity)
	{
		EditGyro(90f / Mathf.Max(0.01f, sensitivity));
	}

	// actual phone pos = neutral pos (0,0)
	public static void CalibrateGyro()
	{
		Vector3 g = Input.acceleration;
		if (g.sqrMagnitude < 0.01f) return; // pas de capteur (éditeur)
		// rotation qui ramène la gravité actuelle sur celle d'un téléphone à plat (0,0,-1)
		gyroCalibration = Quaternion.FromToRotation(g.normalized, Vector3.back);
	}

	public static void ResetGyroCalibration()
	{
		gyroCalibration = Quaternion.identity;
	}

	public static void DisableGyro()
	{
		Input.gyro.enabled = false;
	}

	// read gyro
	private static Quaternion AndroidToUnity(Quaternion q) => Quaternion.Normalize(new Quaternion(-q.x, -q.z, -q.y, q.w));
	public static Quaternion ReadGyroAttitudeRotation()
	{
		return AndroidToUnity(Input.gyro.attitude);
	}
	
	public static float ReadGyroAccelerationMagnitude()
	{
		return Input.acceleration.magnitude;
	}
	
	// vector magnitude <= 1 (can be less)
	public static Vector2 ReadMovement2D()
	{
		Vector2 dir = Vector2.zero;

		// gyro : gravité ramenée dans le repère calibré, puis convertie en angles
		Vector3 g = gyroCalibration * Input.acceleration.normalized;
		float angleX = Mathf.Asin(Mathf.Clamp(g.x, -1f, 1f)) * Mathf.Rad2Deg;
		float angleY = Mathf.Asin(Mathf.Clamp(g.y, -1f, 1f)) * Mathf.Rad2Deg;
		dir += new Vector2(angleX, angleY) / accelerationAngleForMax;

		// debug using keyboard
		dir += new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

		// clamp acceleration vector to unit sphere
		if (dir.sqrMagnitude > 1) dir.Normalize();
		return dir;
	}
}