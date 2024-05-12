using Serilog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TGMS.TollCollector.Utils {
    public static class FormUtility
    {
        public static void InvokeAction(this Control ctrl, Action action)
        {
            try {
                if (ctrl.InvokeRequired) {
                    ctrl.Invoke(action);
                }
                else {
                    action();
                }
            }
            catch (Exception ex) {
                Log.Error(ex, ex.ToString());
            }
        }

        public static void ShowMe(Form form)
        {
            if (form.WindowState == FormWindowState.Minimized)
            {
                form.WindowState = FormWindowState.Normal;
            }
            // get our current "TopMost" value (ours will always be false though)
            bool top = form.TopMost;
            // make our form jump to the top of everything
            form.TopMost = true;
            // set it back to whatever it was
            form.TopMost = top;
        }

        public static void CenterForm(Form form) {
            foreach (var s in Screen.AllScreens) {
                if (s.WorkingArea.Contains(form.Location)) {
                    int screenH = s.WorkingArea.Height / 2;
                    int screenW = s.WorkingArea.Width / 2;

                    int top = (screenH + s.WorkingArea.Top) - form.Width / 2;
                    int left = (screenW + s.WorkingArea.Left) - form.Height / 2;
                    form.Location = new Point(0, 0);
                    break;
                }
            }
        }

        private static readonly Action<Control, ControlStyles, bool> SetStyle =
            (Action<Control, ControlStyles, bool>)Delegate.CreateDelegate(typeof(Action<Control, ControlStyles, bool>),
            typeof(Control).GetMethod("SetStyle", BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(ControlStyles), typeof(bool) }, null));
        public static void DisableSelect(this Control target) {
            SetStyle(target, ControlStyles.Selectable, false);
        }

        public static void EnableSelect(this Control target) {
            SetStyle(target, ControlStyles.Selectable, true);
        }

        public static void DisableKeyboardTriggerOnButtons(this Form form) {
            foreach (var control in form.Controls) {
                if (control is Button) {
                    var btn = control as Button;
                    if (btn != null) {
                        btn.DisableSelect();
                    }
                }
            }
        }

        public static void EnableKeyboardTriggerOnButtons(this Form form) {
            foreach (var control in form.Controls) {
                if (control is Button) {
                    var btn = control as Button;
                    if (btn != null) {
                        btn.EnableSelect();
                    }
                }
            }
        }
    }
}
