namespace DS.Foundation.WebApi.Notification
{
    public interface ISystemNotifier
    {
        bool SendMessage(string message);
    }
}
