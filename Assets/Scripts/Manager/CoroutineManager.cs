using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Sirenix.Serialization;
using UnityEditor;
using UnityEngine;

public class CoroutineManager:MonoBehaviour
{
    private static CoroutineManager instance;
    public static CoroutineManager Instance => instance;

    private Dictionary<string, TaskLists> taskGps = new Dictionary<string, TaskLists>();


    public class TaskLists
    {
        public List<CoroutineTask> tasks = new List<CoroutineTask>();
        public event Action onComplete;

        public void TriggerOnComplete()
        {
            onComplete?.Invoke();
            onComplete = null;
        }
    }

    public class CoroutineTask
    {
        public string groupname;
        public IEnumerator routine;

        public Coroutine handle;
        public bool isPaused;
    }

    void Awake()
    {
        instance = this;
    }

    public void AddTask(IEnumerator routine, string groupname)
    {
        CoroutineTask task = new CoroutineTask { groupname = groupname, routine = routine };
        if (!taskGps.ContainsKey(groupname))
        {
            taskGps[groupname] = new TaskLists();
        }
        taskGps[groupname].tasks.Add(task);
    }
    
    public void BindCallback(string groupName, Action callback)
    {
        if (!taskGps.ContainsKey(groupName))
        {
            return;
        }
        taskGps[groupName].onComplete += callback;
    }
    public void StopGroup(string groupName)
    {
        if (taskGps.TryGetValue(groupName, out TaskLists group))
        {
            foreach (CoroutineTask task in group.tasks)
            {
                if (task != null && task.handle != null)
                {
                    StopCoroutine(task.handle);
                }
            }
            group.tasks.Clear();
        }
    }

    public bool TaskInGroupIsEmpty(string groupName)
    {
        if (!taskGps.ContainsKey(groupName))
        {
            return true;
        }
        return taskGps[groupName].tasks.Count == 0;
    }

    private IEnumerator RunTask(CoroutineTask task)
    {
        while (true)
        {
            if (task.isPaused)
            {
                yield return null;
                continue;
            }
            if (!task.routine.MoveNext())
            {
                break;
            }
            yield return task.routine.Current;
        }
    }

     public void StartGroup(string groupName)
    {
        if (!taskGps.ContainsKey(groupName))
        {
            return;
        }
        StartCoroutine(startGrouptask(taskGps[groupName]));
    }
    private IEnumerator startGrouptask(TaskLists list)
    {
        List<CoroutineTask> tasks = list.tasks;
        while (tasks.Count > 0)
        {
            yield return tasks[0].handle = StartCoroutine(RunTask(tasks[0]));
            if (tasks.Count > 0)
            {
                tasks.RemoveAt(0);
            }

        }
        list.TriggerOnComplete();
    }
      public void PauseGroup(string groupName)
    {
        if(taskGps.TryGetValue(groupName, out TaskLists group))
        {
            foreach(CoroutineTask task in group.tasks)
            {
                task.isPaused = true;
            }
        }
    }

    
    
    
    
    public void ResumeGroup(string groupName)
    {
        if (taskGps.TryGetValue(groupName, out TaskLists group))
        {
            foreach (CoroutineTask task in group.tasks)
            {
                task.isPaused = false;
            }
        }
    }
}