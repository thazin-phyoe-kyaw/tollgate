using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GunaTest {
    public static class ButtonUtil {
        public static void AttachButtonHandlers(Dictionary<IButtonControl, Action<object, EventArgs>> buttonHandlers) {
            foreach (var entry in buttonHandlers) {
                var button = entry.Key;
                Observable.FromEventPattern<EventArgs>(button, "Click")
                    .ThrottleFirst(TimeSpan.FromSeconds(1))
                    .Subscribe(evt => {
                        entry.Value(evt.Sender, evt.EventArgs);
                    });
            }
        }
    }
}
