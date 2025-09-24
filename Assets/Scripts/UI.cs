using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI : MonoBehaviour
{
    public vectorcal vectorcal;

    public GameObject polariMicro;
    public int qtsp = 0;

    public GameObject tP_obj;
    public GameObject bP_obj;

    public GameObject tP_3D;
    public GameObject bP_3D;

    [SerializeField] public TMP_InputField tP;
    [SerializeField] public TMP_InputField bP;

    public GameObject stageObj;

    public GameObject stageObj_3D;

    [SerializeField] public Slider stageAngle;

    public TextMeshProUGUI Mineral_TMP;

    public TextMeshProUGUI Luminosity_TMP;

    public TextMeshProUGUI I;

    [SerializeField] public bool OnOff = false;

    public TextMeshProUGUI OnOff_TMP;

    void Start()
    {
        Mineral_TMP.text = "Quartz";
        Luminosity_TMP.text = "none";
        I.text = "none";
    }

    void Update()
    {

        if (tP != null && tP_obj != null)
        {
            float angleT = ParseAngle(tP.text);
            Vector3 rot = tP_obj.transform.eulerAngles;
            rot.z = angleT;
            tP_obj.transform.eulerAngles = rot;

            Vector3 tp_rot_3D = tP_3D.transform.eulerAngles;
            tp_rot_3D.y = angleT;
            tP_3D.transform.eulerAngles = tp_rot_3D;
        }

        if (bP != null && bP_obj != null)
        {
            float angleB = ParseAngle(bP.text);
            Vector3 rot = bP_obj.transform.eulerAngles;
            rot.z = angleB;
            bP_obj.transform.eulerAngles = rot;

            Vector3 bp_rot_3D = bP_3D.transform.eulerAngles;
            bp_rot_3D.y = angleB;
            bP_3D.transform.eulerAngles = bp_rot_3D;
        }

        if (stageObj != null && stageAngle != null) {
            stageAngle.maxValue = 360;
            stageAngle.minValue = 0;

            Vector3 rot_stage = stageObj.transform.eulerAngles;
            rot_stage.z = stageAngle.value;
            stageObj.transform.eulerAngles = rot_stage;

            Vector3 rot_stage_3D = stageObj_3D.transform.eulerAngles;
            if (qtsp %2 == 0) {
                rot_stage_3D.y = stageAngle.value;
            }
            else {
                rot_stage_3D.x = stageAngle.value;
            }
            stageObj_3D.transform.eulerAngles = rot_stage_3D;
        }
    }

    public void qt()
    {
        if (polariMicro != null)
        {
            polariMicro.transform.Rotate(0f, 0f, 90f);

            qtsp++;
        }
    }

    public void st()
    {
        float lu = vectorcal.Calculator(Mineral_TMP.text);

        string result = "luminosity";

        if (!OnOff)
        {
            if (lu >= 0.9f)
            {
                result = "transmitting";
            }
            else if (lu >= 0.6f)
            {
                result = "light";
            }
            else if (lu >= 0.3f)
            {
                result = "normal";
            }
            else if (lu >= 0.05f)
            {
                result = "dark";
            }
            else
            {
                result = "extinction";
            }

            Luminosity_TMP.text = result;
            I.text = "I = " + lu.ToString("F3");

            OnOff_TMP.text = "stop";
            OnOff = true;
        }
        else {
            OnOff_TMP.text = "start";
            OnOff = false;
        }
    }


    public void qz() {
        Mineral_TMP.text = "Quartz";
    }

    public void fd()
    {
        Mineral_TMP.text = "Feldspar";
    }

    public void mc()
    {
        Mineral_TMP.text = "Muscovite";
    }

    public void ca()
    {
        Mineral_TMP.text = "Calcite";
    }

    public void bi()
    {
        Mineral_TMP.text = "Biotite";
    }

    public void ol()
    {
        Mineral_TMP.text = "Olivine";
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
}
