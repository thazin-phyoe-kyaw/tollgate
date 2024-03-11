using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TGMS.TollCollector.Utils {
    public static class RxHelper {
        public static IObservable<EventPattern<EventArgs>> ToClickOb(this Button btn) {
            return Observable.FromEventPattern<EventArgs>(btn, "Click");
        }

        public static IDisposable SubscribeClick(this Button btn, Action<EventPattern<EventArgs>> subscriber) {
            return btn.ToClickOb().Subscribe(ev => InvokeAction(ev, subscriber));
        }

        public static IObservable<EventPattern<EventArgs>> ToClickOb(this IEnumerable<Button> btns) {
            return btns.Select(b => Observable.FromEventPattern<EventArgs>(b, "Click")).Merge();
        }

        public static IDisposable SubscribeClick(this IEnumerable<Button> btns, Action<EventPattern<EventArgs>> subscriber) {
            return btns.ToClickOb().Subscribe(ev => InvokeAction(ev, subscriber));
        }

        public static IObservable<EventPattern<EventArgs>> ToLoadOb(this Form frm) {
            return Observable.FromEventPattern<EventArgs>(frm, "Load");
        }

        public static IDisposable SubscribeLoad(this Form frm, Action<EventPattern<EventArgs>> subscriber) {
            return frm.ToLoadOb().Subscribe(ev => InvokeAction(ev, subscriber));
        }

        public static IObservable<EventPattern<EventArgs>> ToClosingOb(this Form frm) {
            return Observable.FromEventPattern<EventArgs>(frm, "FormClosing");
        }

        public static IDisposable SubscribeClosing(this Form frm, Action<EventPattern<EventArgs>> subscriber) {
            return frm.ToClosingOb().Subscribe(ev => InvokeAction(ev, subscriber));
        }

        private static void InvokeAction(EventPattern<EventArgs> arg, Action<EventPattern<EventArgs>> action) {
            if (arg.Sender is Control control){
                var parentForm = control.FindForm();
                if (parentForm.InvokeRequired) {
                    parentForm.InvokeAction(() => action(arg));
                }
                else {
                    action(arg);
                }
            }
        }
    }
}
