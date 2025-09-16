using DSharp.Components.DMenuComponent;
using DSharp.Components.DNavBarComponent;
using DSharp.Services;
using DSharp.Theme;
using Microsoft.AspNetCore.Mvc;

namespace DSharp.Controllers;

[Controller]
[Route("home")]
public class HomeController(IDRenderer ds)
    : ControllerBase
{
    [HttpGet]
    public IActionResult Test()
    {
        var navBar = ds.Create("ds-navbar") as DNavBar;
        
        var menu = ds.Create("ds-menu") as DMenu;
        menu.Icon = ds.Create("ds-icon", new { Name = "bars" }) as DIcon;
        menu.Label = "Test menu";
        
        var subMenu = ds.Create("ds-menu") as DMenu;
        subMenu.Icon = ds.Create("ds-icon", new { Name = "user" }) as DIcon;
        subMenu.Label = "Test submenu";
        
        var action = new DAction
        {
            Icon = ds.Create("ds-icon", new { Name = "file" }) as DIcon,
            Href = "http://localhost",
            Label = "Test action"
        };

        menu.SubMenus.Add(subMenu);
        menu.Actions.Add(action);
        
        navBar.Menus.Add(menu);

        ds.ViewData["Title"] = "Modified title";
        
        return Content(ds.Render(navBar.ViewPath, navBar), "text/html");
    }
}