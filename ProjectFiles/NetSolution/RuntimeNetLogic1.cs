#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        var missatge = Project.Current.GetVariable("Model/Variable1");
        if (missatge == null)
            return;

        // Keep the actual value as an integer, but write a formatted two-digit
        // string to a separate display variable. This ensures leading zeros
        // are shown only for display purposes.
        var missatgeDisplay = Project.Current.GetVariable("Model/Variable1_Display");

        int intValue = 0;
        var rawValue = missatge.Value;
        if (rawValue != null)
        {
            var s = rawValue.ToString();
            if (!int.TryParse(s, out intValue))
            {
                double d;
                if (double.TryParse(s, out d))
                    intValue = (int)d;
                else
                    intValue = 0;
            }
        }

        if (missatgeDisplay != null)
            missatgeDisplay.Value = intValue.ToString("D2");
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }
}
