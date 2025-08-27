namespace WebHookDemo.Domain.Enums;

public enum OutboxStatus
{
    Pending,
    Retrying,
    Succeeded,
    DeadLetter
}