namespace XrmTools.Samples.Plugins;

using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using XrmTools.Meta.Attributes;

[Plugin]
[Step("Create", "contact", Stages.PreOperation, ExecutionMode.Synchronous)]
[Step("Update", "contact", "parentcustomerid", Stages.PreOperation, ExecutionMode.Synchronous)]
public class ContactOwnerSyncPlugin : IPlugin
{
    public void Execute(IServiceProvider serviceProvider)
    {
        var context = (IPluginExecutionContext)serviceProvider
            .GetService(typeof(IPluginExecutionContext));

        var tracing = (ITracingService)serviceProvider
            .GetService(typeof(ITracingService));

        var serviceFactory = (IOrganizationServiceFactory)serviceProvider
            .GetService(typeof(IOrganizationServiceFactory));

        var service = serviceFactory.CreateOrganizationService(
            context.UserId); 

        tracing.Trace("ContactOwnerSyncPlugin started.");

        if (!context.InputParameters.Contains("Target") ||
            context.InputParameters["Target"] is not Entity target ||
            target.LogicalName != "contact")
        {
            tracing.Trace("Target is not a Contact. Skipping.");
            return;
        }
        
        var  parent = target.GetAttributeValue<EntityReference>(
            "parentcustomerid");

        if (parent == null || parent.LogicalName != "account")
        {
            tracing.Trace("No parent Account found. Skipping.");
            return;
        }

        tracing.Trace("Retrieving owner of Account {0}.", parent.Id);

        var account = service.Retrieve(
            "account",
            parent.Id,
            new ColumnSet("ownerid"));

        var owner = account.GetAttributeValue<EntityReference>(
            "ownerid");

        if (owner == null)
        {
            tracing.Trace("Account has no owner. Skipping.");
            return;
        }

        target["ownerid"] = owner;
        tracing.Trace("Contact owner set to {0}.", owner.Id);
    }
}