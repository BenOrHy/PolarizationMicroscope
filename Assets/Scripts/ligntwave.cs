using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightWave : MonoBehaviour
{
    public Transform lightSource;
    public Transform lowerPolarizer;
    public Transform stage;
    public Transform upperPolarizer;

    public vectorcal vectorCal;
    public UI ui;

    public string mineral = "Quartz";

    public int points = 600;
    public float amplitudeScale = 6f;

    private LineRenderer line;

    void Start()
    {
        line = gameObject.AddComponent<LineRenderer>();
        line.positionCount = points;
        line.widthMultiplier = 0.02f;
        line.material = new Material(Shader.Find("Sprites/Default"));

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.cyan, 0f),
                new GradientColorKey(Color.blue, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
            }
        );
        line.colorGradient = gradient;
    }

    void Update()
    {
        if (!ui.OnOff)
        {
            if (line != null)
                line.positionCount = 0;
            return;
        }

        Vector3 startPos = lightSource.position;

        float distLightToLower = Vector3.Distance(lightSource.position, lowerPolarizer.position);
        float distLowerToStage = Vector3.Distance(lowerPolarizer.position, stage.position);
        float distStageToUpper = Vector3.Distance(stage.position, upperPolarizer.position);
        float totalDist = distLightToLower + distLowerToStage + distStageToUpper;

        float thetaBP = Mathf.Deg2Rad * ParseAngle(ui.bP.text);
        float thetaStage = Mathf.Deg2Rad * ui.stageAngle.value;
        float thetaTP = Mathf.Deg2Rad * ParseAngle(ui.tP.text);

        float delta = vectorCal.GetDelta(mineral);

        if (line.positionCount != points)
            line.positionCount = points;

        for (int i = 0; i < points; i++)
        {
            float z = (i / (float)points) * totalDist;
            float t = Time.time;

            Vector2 E = new Vector2(
                Mathf.Sin(2 * Mathf.PI * z / vectorCal.wavelength - t),
                Mathf.Sin(2 * Mathf.PI * z / vectorCal.wavelength - t + Mathf.PI / 2f)
            );

            if (z < distLightToLower)
            {
                //광원 -> 하부니콜
                E = PolarizerTransform(E, thetaBP);
            }
            else if (z < distLightToLower + distLowerToStage)
            {
                //하부니콜 -> 박편
            }
            else
            {
                //박편 -> 상부니콜
                E = StageTransform(E, delta, thetaStage);
                E = PolarizerTransform(E, thetaTP);
            }

            Vector3 pos = startPos + new Vector3(E.x * amplitudeScale, z, E.y * amplitudeScale);
            line.SetPosition(i, pos);
        }
    }

    float ParseAngle(string text)
    {
        if (float.TryParse(text, out float val))
            return Mathf.Clamp(val, 0f, 360f);
        return 0f;
    }

    Vector2 StageTransform(Vector2 E, float delta, float theta)
    {
        float cos = Mathf.Cos(theta);
        float sin = Mathf.Sin(theta);

        float Ex_rot = cos * E.x + sin * E.y;
        float Ey_rot = -sin * E.x + cos * E.y;

        float Ex_new = Ex_rot;
        float Ey_new = Ey_rot * Mathf.Cos(delta) - Ex_rot * Mathf.Sin(delta);

        float Ex_final = cos * Ex_new - sin * Ey_new;
        float Ey_final = sin * Ex_new + cos * Ey_new;

        return new Vector2(Ex_final, Ey_final);
    }

    Vector2 PolarizerTransform(Vector2 E, float theta)
    {
        float cos = Mathf.Cos(theta);
        float sin = Mathf.Sin(theta);

        float Epar = cos * E.x + sin * E.y;
        return new Vector2(Epar * cos, Epar * sin);
    }
}
