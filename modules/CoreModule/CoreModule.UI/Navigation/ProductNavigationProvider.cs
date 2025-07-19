using Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreModule.Ui.Nav;
public class EventTypeNavigationProvider : INavigationProvider
{
    public IEnumerable<NavMenuItem> GetMenuItems()
    {
        return new[]
        {
            new NavMenuItem
            {
                Title = "Core Module",
                Url = "/Component/razor",
                Icon = "oi oi-box"
            },
        };
    }
}