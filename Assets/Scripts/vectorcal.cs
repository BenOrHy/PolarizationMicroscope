using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class vectorcal : MonoBehaviour
{
    public UI ui;

    public float TPAngle = 0;    // 상부니콜 각도
    public float BPAngle = 0;    // 하부니콜 각도
    public float StageAngle = 0; // 시료 축 각도

    public float thickness = 30e-6f;   // 박편 두께 (30 μm)
    public float wavelength = 550e-9f; // 빛 파장 (550 nm)
    public float I0 = 1.0f;            // 입사광 강도

    private Dictionary<string, float> birefringenceTable = new Dictionary<string, float>()
    {
        {"Quartz", 0.009f}, //석영
        {"Feldspar", 0.008f}, //석영
        {"Muscovite", 0.035f}, //무스코바이트
        {"Calcite", 0.172f}, //방해석
        {"Biotite", 0.033f}, //흑운모
        {"Olivine", 0.036f} //감람석
    };

    void Update()
    {
        TPAngle = ParseAngle(ui.tP.text);
        BPAngle = ParseAngle(ui.bP.text);
        StageAngle = ui.stageAngle.value;
    }

    float ParseAngle(string text)
    {
        float val;
        if (float.TryParse(text, out val))
        {
            return Mathf.Clamp(val, 0f, 360f);
        }
        return 0f;
    }

    public float GetDelta(string mineral)
    {
        if (!birefringenceTable.ContainsKey(mineral))
        {
            Debug.LogWarning("해당 광물 복굴절 값 없음: " + mineral);
            return 0f;
        }

        float deltaN = birefringenceTable[mineral];
        float delta = (2f * Mathf.PI / wavelength) * thickness * deltaN;
        return delta;
    }

    public float Calculator(string mineral)
    {
        float thetaA = TPAngle * Mathf.Deg2Rad;
        float thetaP = BPAngle * Mathf.Deg2Rad;
        float thetaS = StageAngle * Mathf.Deg2Rad;

        float delta = GetDelta(mineral);

        float term1 = Mathf.Cos(thetaA - thetaP);
        term1 *= term1;

        float term2 = Mathf.Sin(2 * (thetaS - thetaP))
                    * Mathf.Sin(2 * (thetaS - thetaA))
                    * Mathf.Sin(delta / 2f) * Mathf.Sin(delta / 2f);

        float I = I0 * (term1 - term2);

        return I;
    }
}
