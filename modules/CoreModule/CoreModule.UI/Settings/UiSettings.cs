using SettingModule.Contracts;
using SettingModule.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreModule.Ui.Settings;

public class UiSetting : ISettingDefinationProvider
{
    public string ModuleName = "CoreModule";
    public async Task Define(ISettingDefinationContext context)
    {
        //await context.Add(new SettingDefinition { Name = "Host", ModuleName = ModuleName, DefaultValue = "localhost", IsEncrypted = false });
    }

}