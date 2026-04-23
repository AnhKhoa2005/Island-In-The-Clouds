using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class TimelineController : SingleTon<TimelineController>
{
    [ShowInInspector] Dictionary<string, PlayableDirector> playableDirectors = new Dictionary<string, PlayableDirector>();

    protected override void LoadComponentRuntime()
    {
        base.LoadComponentRuntime();
        PlayableDirector[] playableDirectorsArray = GameObject.FindObjectsOfType<PlayableDirector>(true);
        foreach (PlayableDirector playableDirector in playableDirectorsArray)
        {
            if (playableDirectors.ContainsKey(playableDirector.name))
                continue;

            playableDirectors.Add(playableDirector.name, playableDirector);
        }
    }

    public void PlayTimeline(string timelineName)
    {
        if (playableDirectors.ContainsKey(timelineName))
        {
            playableDirectors[timelineName].Play();
        }
    }
}
