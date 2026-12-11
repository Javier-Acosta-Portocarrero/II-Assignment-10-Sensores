
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SensorManager : MonoBehaviour
{
    public TMP_Text accelerometerText;
    public TMP_Text gyroscopeText;
    public TMP_Text gravityText;
    public TMP_Text attitudeText;
    public TMP_Text linearAccelerationText;
    public TMP_Text magneticFieldText;
    public TMP_Text lightText;
    public TMP_Text pressureText;
    public TMP_Text proximityText;
    public TMP_Text humidityText;

    public TMP_Text compassText;
    public TMP_Text gpsText;

    void Start()
    {
        // Activar todos los sensores disponibles.
        foreach (var device in InputSystem.devices)
        {
            if (device is Sensor)
            {
                InputSystem.EnableDevice(device);
            }
        }

        // Activar brújula y GPS.
        Input.compass.enabled = true;
        Input.location.Start(1f, 1f);
    }

    void Update()
    {
        UpdateAccelerometer();
        UpdateGyroscope();
        UpdateGravity();
        UpdateAttitude();
        UpdateLinearAcceleration();
        UpdateMagneticField();
        UpdateLight();
        UpdatePressure();
        UpdateProximity();
        UpdateHumidity();

        UpdateCompass();
        UpdateGPS();
    }

    void UpdateAccelerometer()
    {
        if (Accelerometer.current != null)
        {
            Vector3 value = Accelerometer.current.acceleration.ReadValue();
            accelerometerText.text = $"Acelerómetro\nx : {value.x:F2}\ny:  {value.y:F2}\nz : {value.z:F2}";
        }
        else
        {
            accelerometerText.text = "Acelerómetro\nx : No disponible\ny:  No disponible\nz : No disponible";
        }
    }

    void UpdateGyroscope()
    {
        if (UnityEngine.InputSystem.Gyroscope.current != null)
        {
            Vector3 value = UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue();
            gyroscopeText.text = $"Giroscopio\nVelocidad angular :\n({value.x:F2}, {value.y:F2}, {value.z:F2})";
        }
        else
        {
            gyroscopeText.text = "Giroscopio\nVelocidad angular :\nNo disponible";
        }
    }

    void UpdateGravity()
    {
        if (GravitySensor.current != null)
        {
            Vector3 value = GravitySensor.current.gravity.ReadValue();
            gravityText.text = $"Gravedad\nx : {value.x:F2}\ny:  {value.y:F2}\nz : {value.z:F2}";
        }
        else
        {
            gravityText.text = "Gravedad\nx : No disponible\ny:  No disponible\nz : No disponible";
        }
    }

    void UpdateAttitude()
    {
        if (AttitudeSensor.current != null)
        {
            Quaternion value = AttitudeSensor.current.attitude.ReadValue();
            attitudeText.text = $"Orientación\nx : {value.x:F2}\ny:  {value.y:F2}\nz : {value.z:F2}\nw : {value.w:F2}";
        }
        else
        {
            attitudeText.text = "Orientación\nx : No disponible\ny:  No disponible\nz : No disponible\nw : No disponible";
        }
    }

    void UpdateLinearAcceleration()
    {
        if (LinearAccelerationSensor.current != null)
        {
            Vector3 value = LinearAccelerationSensor.current.acceleration.ReadValue();
            linearAccelerationText.text = $"Aceleración Lineal\nx : {value.x:F2}\ny:  {value.y:F2}\nz : {value.z:F2}";
        }
        else
        {
            linearAccelerationText.text = "Aceleración Lineal\nx : No disponible\ny:  No disponible\nz : No disponible";
        }
    }

    void UpdateMagneticField()
    {
        if (MagneticFieldSensor.current != null)
        {
            Vector3 value = MagneticFieldSensor.current.magneticField.ReadValue();
            magneticFieldText.text = $"Campo Magnético\nx : {value.x:F2}\ny:  {value.y:F2}\nz : {value.z:F2}\nmicroT : {value.magnitude:F2}";
        }
        else
        {
            magneticFieldText.text = "Campo Magnético\nx : No disponible\ny:  No disponible\nz : No disponible\nmicroT : No disponible";
        }
    }

    void UpdateLight()
    {
        if (LightSensor.current != null)
        {
            float value = LightSensor.current.lightLevel.ReadValue();
            lightText.text = $"Luz Ambiental\nLux : {value:F2}";
        }
        else
        {
            lightText.text = "Luz Ambiental\nLux : No disponible";
        }
    }

    void UpdatePressure()
    {
        if (PressureSensor.current != null)
        {
            float value = PressureSensor.current.atmosphericPressure.ReadValue();
            pressureText.text = $"Presión Atmosférica\nhPa : {value:F2}";
        }
        else
        {
            pressureText.text = "Presión Atmosférica\nhPa : No disponible";
        }
    }

    void UpdateProximity()
    {
        if (ProximitySensor.current != null)
        {
            float value = ProximitySensor.current.distance.ReadValue();
            proximityText.text = $"Proximidad\nDistancia(cm) : {value:F2}";
        }
        else
        {
            proximityText.text = "Proximidad\nDistancia(cm) : No disponible";
        }
    }

    void UpdateHumidity()
    {
        if (HumiditySensor.current != null)
        {
            float value = HumiditySensor.current.relativeHumidity.ReadValue();
            humidityText.text = $"Humedad\nPorcentaje : {value:F2}%";
        }
        else
        {
            humidityText.text = "Humedad\nPorcentaje : No disponible";
        }
    }

    void UpdateCompass()
    {
        if (Input.compass.enabled)
        {
            compassText.text = $"Brújula\nRumbo : {Input.compass.trueHeading:F0}°";
        }
        else
        {
            compassText.text = "Brújula\nRumbo : No disponible";
        }
    }

    void UpdateGPS()
    {
        if (Input.location.status == LocationServiceStatus.Running)
        {
            LocationInfo location = Input.location.lastData;

            gpsText.text = $"GPS\nLatitud : {location.latitude:F2}\nLongitud : {location.longitude:F2}";
        }
        else
        {
            gpsText.text = "GPS\nLatitud : No disponible\nLongitud : No disponible";
        }
    }

    void OnDestroy()
    {
        Input.compass.enabled = false;

        if (Input.location.status == LocationServiceStatus.Running)
        {
            Input.location.Stop();
        }

        foreach (var device in InputSystem.devices)
        {
            if (device is Sensor && device.enabled)
            {
                InputSystem.DisableDevice(device);
            }
        }
    }
}
