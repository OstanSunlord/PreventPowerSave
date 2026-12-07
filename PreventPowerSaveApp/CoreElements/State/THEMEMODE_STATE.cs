using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreventPowerSave.CoreElements.State
{
    public enum THEMEMODE_STATE
    {
        [Description("Light")]
        LightMode = 0,
        [Description("Dark")]
        DarkMode = 1,
        [Description("Use Windows setting")]
        System = 2
    }
}
