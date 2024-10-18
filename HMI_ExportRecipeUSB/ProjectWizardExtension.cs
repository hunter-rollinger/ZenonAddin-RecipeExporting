using System;
using Scada.AddIn.Contracts;
using System.IO;
using System.Linq;
using Scada.AddIn.Contracts.Function;
using System.Collections.Generic;
using Scada.AddIn.Contracts.Variable;

namespace HMI_ExportRecipeUSB
{
    /// <summary>
    /// Description of Project Wizard Extension.
    /// </summary>
    [AddInExtension("HMI Export Recipe USB", "HMI Find first removable device and export recipe")]
    public class ExportAllRecipes : IProjectWizardExtension
    {
        #region IProjectWizardExtension implementation

        public void Run(IProject context, IBehavior behavior)
        {
            List<DriveInfo> driveList = DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Removable).ToList<DriveInfo>();
            if (driveList.Count > 0)
            {
                string datetoday = String.Format("{0}{1}{2}", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                string exportPath = Path.Combine(driveList[0].Name, "HMI_Export\\HMI_Recipe_" + datetoday + ".xml");

                IFunction fct = context.FunctionCollection["rgm_ExportAllRecipes"];
                fct.SetDynamicProperty("Filter[0].ExportFile", exportPath);
                fct.Execute();
                context.VariableCollection["System_Popup_Enum_Delayed"].SetValue(0, 69);
            }
            else
            {
                context.VariableCollection["System_Popup_Enum"].SetValue(0, 40);
            }
        }

        #endregion
    }

    /// <summary>
    /// Description of Project Wizard Extension.
    /// </summary>
    [AddInExtension("HMI Import Recipe USB", "HMI Find first removable device and import recipe")]
    public class ImportAllRecipes : IProjectWizardExtension
    {
        #region IProjectWizardExtension2 implementation

        public void Run(IProject context, IBehavior behavior)
        {
            List<DriveInfo> driveList = DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Removable).ToList<DriveInfo>();
            if (driveList.Count > 0)
            {
                string[] recipeexported = Directory.GetFiles(Path.Combine(driveList[0].Name, "HMI_Export"), "HMI_Recipe_*.xml");
                //string exportPath = Path.Combine(driveList[0].Name, "recipe.xml");
                if (recipeexported.Length > 0)
                {
                    IFunction fct = context.FunctionCollection["rgm_ImportAllRecipes_Global_HMI"];
                    fct.SetDynamicProperty("Filter[0].ExportFile", recipeexported[0]);
                    fct.Execute();

                    fct = context.FunctionCollection["rgm_ImportAllRecipes_SubSystem1_HMI"];
                    fct.SetDynamicProperty("Filter[0].ExportFile", recipeexported[0]);
                    fct.Execute();

                    fct = context.FunctionCollection["rgm_ImportAllRecipes_SubSystem2_HMI"];
                    fct.SetDynamicProperty("Filter[0].ExportFile", recipeexported[0]);
                    fct.Execute();

                    fct = context.FunctionCollection["rgm_ImportAllRecipes_Settings"];
                    fct.SetDynamicProperty("Filter[0].ExportFile", recipeexported[0]);
                    fct.Execute();
                    context.VariableCollection["System_Popup_Enum_Delayed"].SetValue(0, 70);
                }
                else
                {
                    context.VariableCollection["System_Popup_Enum"].SetValue(0, 41);
                }
            }
            else
            {
                context.VariableCollection["System_Popup_Enum"].SetValue(0, 40);
            }

        }

        #endregion
    }
}