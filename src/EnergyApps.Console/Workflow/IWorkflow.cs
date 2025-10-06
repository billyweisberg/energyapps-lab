using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Jeppesen.Tripkit
{
  public interface IWorkflow
  {
    Dictionary<string,object> Data { get; }

    ObservableCollection<IWorkflowStep> Steps { get; set; }

    WorkflowStatus Status { get; set; }

    IWorkflowStep CurrentStep { get; set; }

    void EndStep(IWorkflowStep step);

    WorkflowResult Result { get; set; }

    bool IsComplete { get; set; }
  }
}
