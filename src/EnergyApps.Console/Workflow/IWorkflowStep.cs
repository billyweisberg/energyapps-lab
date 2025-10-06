using System;
using System.Collections.Generic;
using System.Text;

namespace Jeppesen.Tripkit
{
  public interface IWorkflowStep
  {
    int Id { get; }
    string Name { get; set; }
    
    string Description { get; set; }

    void Start();

    void Cancel();

    void End();

    WorkflowStatus Status { get; set; }

    bool IsComplete { get; set; }
  }
}
