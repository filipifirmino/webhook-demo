using System;
using System.Collections.Generic;

namespace WebHookDemo.Domain.Entities;

public class Subscription
{
    private Subscription()
    {
        
    }

    public Subscription(Guid id, string callbackUrl,IEnumerable<string> eventTypes, string secret )
    {
        Id = id;
        CallbackUrl = callbackUrl ?? throw new ArgumentNullException(nameof(callbackUrl));;
        EventTypes = new List<string>(eventTypes ?? throw new ArgumentNullException(nameof(eventTypes)));
        Secret = secret ?? throw new ArgumentNullException(nameof(secret));
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        Active = true;
    }
    
    public Guid Id { get; private set; }
    public string CallbackUrl { get; private set; } = "";
    public List<string> EventTypes { get; private set; } = new();
    public string Secret { get; private set; } = "";
    public bool Active { get; private set; }
    public DateTime CreatedAt{ get; private set; }
    public DateTime UpdatedAt{ get; private set; }
    
    public void Deactivate()
    {
        Active = false;
        UpdatedAt = DateTime.UtcNow;
    }
   
}