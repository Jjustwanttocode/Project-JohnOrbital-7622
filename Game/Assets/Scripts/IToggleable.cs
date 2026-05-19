public interface IToggleable
{
    //wrapper for IActivatable to prevent infinite recursion
    void OnTurnOn();
    void OnTurnOff();

}
