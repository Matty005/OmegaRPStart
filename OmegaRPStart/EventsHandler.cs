using LabApi.Events.CustomHandlers;
using MapGeneration;
using MEC;

namespace OmegaRPStart;
public class EventsHandler : CustomEventsHandler
{
    public override void OnServerRoundStarted()
    {
        if (Plugin.Announce.Config != null)
        {
            LabApi.Features.Wrappers.Cassie.Message(Plugin.Announce.Config.Words, Plugin.Announce.Config.CustomSubtitles);
            Timing.RunCoroutine(Plugin.Announce.Config.LockDownZone(32, true));
        }
        else
            return;
    }
}