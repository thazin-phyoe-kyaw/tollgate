using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GunaTest {
    public static class RxExtensions {
        // ThrottleFirst extension method
        public static IObservable<T> ThrottleFirst<T>(this IObservable<T> source, TimeSpan windowDuration) {
            return Observable.Create<T>(observer => {
                var canProcessEvent = true;
                return source.Subscribe(item => {
                    if (canProcessEvent) {
                        observer.OnNext(item);
                        canProcessEvent = false;
                        Observable.Timer(windowDuration).Subscribe(_ => {
                            canProcessEvent = true;
                        });
                    }
                },
                observer.OnError,
                observer.OnCompleted);
            });
        }
    }
}
