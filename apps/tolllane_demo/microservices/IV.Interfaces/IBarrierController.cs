namespace IV.Interfaces {
    public interface IBarrierController : IDisposable {
        public void Initialize();
        public bool Open();
        public bool Close();
        public bool OpenAndHold();
    }
}
