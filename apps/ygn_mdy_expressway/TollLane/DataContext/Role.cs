using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.TollLane.DataContext {
    public enum Role {
        ADMIN = 0,
        MANAGER,
        SUPERVISOR,
        CASHIER,
    }
    public enum UserActivity {
        LogIn = 0,
        LogOut = 1,
        NewVehicle = 2,
        ChangeVehicleClass = 3,
        VIPOn = 4,
        VIPOff = 5,
        GroupOn = 6,
        GroupOff = 7,
        BarrierUp = 8,
        BarrierDown = 9,
        UpdateExtraWeight = 10
    }
}
