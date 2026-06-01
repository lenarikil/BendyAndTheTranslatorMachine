using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000366 RID: 870
	public static class TaskExtensions
	{
		// Token: 0x06001AA5 RID: 6821 RVA: 0x00059FF0 File Offset: 0x000581F0
		public static Task Unwrap(this Task<Task> task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			Task task2;
			if (task.IsCompletedSuccessfully)
			{
				if ((task2 = task.Result) == null)
				{
					return Task.FromCanceled(new CancellationToken(true));
				}
			}
			else
			{
				task2 = Task.CreateUnwrapPromise<VoidTaskResult>(task, false);
			}
			return task2;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0005A025 File Offset: 0x00058225
		public static Task<TResult> Unwrap<TResult>(this Task<Task<TResult>> task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			Task<TResult> task2;
			if (task.IsCompletedSuccessfully)
			{
				if ((task2 = task.Result) == null)
				{
					return Task.FromCanceled<TResult>(new CancellationToken(true));
				}
			}
			else
			{
				task2 = Task.CreateUnwrapPromise<TResult>(task, false);
			}
			return task2;
		}
	}
}
