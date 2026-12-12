namespace GotoPP;

internal sealed class ParallelTaskValue(Task task){public void Wait()=>task.GetAwaiter().GetResult();public bool IsCompleted=>task.IsCompleted;}
