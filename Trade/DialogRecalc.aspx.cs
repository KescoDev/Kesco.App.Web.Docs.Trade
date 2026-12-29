using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Trade
{
    public partial class DialogRecalc : System.Web.UI.Page
    {
        protected string styles_cache = Kesco.Lib.Web.Config.Settings.styles_cache;

        protected void RenderLocationInfo(System.IO.TextWriter w)
        {
            w.WriteLine("try {{ Kesco.globals.settingsFormLocation = '{0}'; }} catch (e) {{ }}", Kesco.Lib.Web.Config.Settings.settings_form_location);
            w.WriteLine("try {{ Kesco.globals.settingsFormLocationAdv = '{0}'; }} catch (e) {{ }}", Kesco.Lib.Web.Config.Settings.settings_form_location_adv);
            w.WriteLine("try {{ Kesco.globals.version = '{0}'; }} catch (e) {{ }}", Kesco.Lib.Web.DataObjectModel.Env.Version);        
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}