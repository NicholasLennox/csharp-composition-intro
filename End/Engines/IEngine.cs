using System;

namespace CompositionDemo.End.Engines
{
    /// <summary>
    /// Simple abstraction for an engine.
    /// We only have one method for this demo, start.
    /// This is to keep the focus on what composition allows us to do.
    /// 
    /// Methods like UseFuel, or Refuel could be later added to this interface, and implemented in the concrete classes.
    /// </summary>
    public interface IEngine
    {
        void Start();
    }
}
