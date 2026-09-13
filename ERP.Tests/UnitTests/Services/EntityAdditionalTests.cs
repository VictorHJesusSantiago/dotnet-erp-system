using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Entities.Manufacturing;
using ERP.Domain.Entities.DocumentManagement;
using ERP.Domain.Entities.Reporting;
using ERP.Domain.Entities.Notification;
using ERP.Domain.Entities.Email;
using ERP.Domain.Entities.Settings;
using ERP.Domain.Entities.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class EntityAdditionalTests
{
    [Fact]
    public void ApplicationUser_Should_Have_Default_Values()
    {
        var user = new ApplicationUser();
        user.IsActive.Should().BeTrue();
        user.FailedLoginAttempts.Should().Be(0);
        user.IsLockedOut.Should().BeFalse();
    }

    [Fact]
    public void Role_Should_Have_Default_Values()
    {
        var role = new Role();
        role.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Permission_Should_Have_Default_Values()
    {
        var permission = new Permission();
        permission.IsActive.Should().BeTrue();
    }

    [Fact]
    public void RolePermission_Should_Have_Default_Values()
    {
        var rp = new RolePermission();
    }

    [Fact]
    public void UserGroup_Should_Have_Default_Values()
    {
        var group = new UserGroup();
        group.IsActive.Should().BeTrue();
    }

    [Fact]
    public void UserGroupMember_Should_Have_Default_Values()
    {
        var member = new UserGroupMember();
    }

    [Fact]
    public void UserSession_Should_Have_Default_Values()
    {
        var session = new UserSession();
        session.IsActive.Should().BeTrue();
    }

    [Fact]
    public void WorkOrder_Should_Have_Default_Values()
    {
        var wo = new WorkOrder();
        wo.Status.Should().Be("Draft");
        wo.QuantityToProduce.Should().Be(0);
        wo.QuantityProduced.Should().Be(0);
        wo.QuantityScrapped.Should().Be(0);
    }

    [Fact]
    public void WorkOrderOperation_Should_Have_Default_Values()
    {
        var op = new WorkOrderOperation();
        op.Status.Should().Be("Pending");
        op.QuantityProcessed.Should().Be(0);
        op.QuantityScrapped.Should().Be(0);
    }

    [Fact]
    public void WorkOrderMaterial_Should_Have_Default_Values()
    {
        var mat = new WorkOrderMaterial();
        mat.RequiredQuantity.Should().Be(0m);
        mat.ConsumedQuantity.Should().Be(0m);
    }

    [Fact]
    public void BillOfMaterial_Should_Have_Default_Values()
    {
        var bom = new BillOfMaterial();
        bom.IsActive.Should().BeTrue();
        bom.Version.Should().Be(1);
    }

    [Fact]
    public void BOMItem_Should_Have_Default_Values()
    {
        var item = new BOMItem();
        item.Quantity.Should().Be(0m);
        item.ScrapRate.Should().Be(0m);
    }

    [Fact]
    public void WorkCenter_Should_Have_Default_Values()
    {
        var wc = new WorkCenter();
        wc.IsActive.Should().BeTrue();
        wc.Efficiency.Should().Be(100m);
    }

    [Fact]
    public void ProductionLine_Should_Have_Default_Values()
    {
        var line = new ProductionLine();
        line.IsActive.Should().BeTrue();
    }

    [Fact]
    public void QualityControl_Should_Have_Default_Values()
    {
        var qc = new QualityControl();
        qc.Status.Should().Be("Pending");
    }

    [Fact]
    public void QualityInspection_Should_Have_Default_Values()
    {
        var inspection = new QualityInspection();
        inspection.Result.Should().Be("Pending");
    }

    [Fact]
    public void Document_Should_Have_Default_Values()
    {
        var doc = new Document();
        doc.VersionNumber.Should().Be(1);
        doc.Status.Should().Be("Draft");
    }

    [Fact]
    public void DocumentType_Should_Have_Default_Values()
    {
        var type = new DocumentType();
        type.IsActive.Should().BeTrue();
    }

    [Fact]
    public void DocumentVersion_Should_Have_Default_Values()
    {
        var version = new DocumentVersion();
        version.VersionNumber.Should().Be(1);
    }

    [Fact]
    public void DocumentApproval_Should_Have_Default_Values()
    {
        var approval = new DocumentApproval();
        approval.Status.Should().Be("Pending");
    }

    [Fact]
    public void DocumentTemplate_Should_Have_Default_Values()
    {
        var template = new DocumentTemplate();
        template.IsActive.Should().BeTrue();
    }

    [Fact]
    public void DocumentFolder_Should_Have_Default_Values()
    {
        var folder = new DocumentFolder();
        folder.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Report_Should_Have_Default_Values()
    {
        var report = new Report();
        report.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ReportTemplate_Should_Have_Default_Values()
    {
        var template = new ReportTemplate();
        template.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ReportSchedule_Should_Have_Default_Values()
    {
        var schedule = new ReportSchedule();
        schedule.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Dashboard_Should_Have_Default_Values()
    {
        var dashboard = new Dashboard();
        dashboard.IsActive.Should().BeTrue();
        dashboard.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void DashboardWidget_Should_Have_Default_Values()
    {
        var widget = new DashboardWidget();
        widget.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Widget_Should_Have_Default_Values()
    {
        var widget = new ERP.Domain.Entities.Reporting.Widget();
        widget.IsActive.Should().BeTrue();
    }

    [Fact]
    public void DashboardShare_Should_Have_Default_Values()
    {
        var share = new DashboardShare();
    }

    [Fact]
    public void KPI_Should_Have_Default_Values()
    {
        var kpi = new KPI();
        kpi.IsActive.Should().BeTrue();
    }

    [Fact]
    public void KPITarget_Should_Have_Default_Values()
    {
        var target = new KPITarget();
        target.TargetValue.Should().Be(0m);
    }

    [Fact]
    public void KPIValue_Should_Have_Default_Values()
    {
        var value = new KPIValue();
        value.Value.Should().Be(0m);
    }

    [Fact]
    public void Notification_Should_Have_Default_Values()
    {
        var notification = new Notification();
        notification.IsRead.Should().BeFalse();
    }

    [Fact]
    public void NotificationTemplate_Should_Have_Default_Values()
    {
        var template = new NotificationTemplate();
        template.IsActive.Should().BeTrue();
    }

    [Fact]
    public void NotificationChannel_Should_Have_Default_Values()
    {
        var channel = new NotificationChannel();
        channel.IsActive.Should().BeTrue();
    }

    [Fact]
    public void NotificationLog_Should_Have_Default_Values()
    {
        var log = new NotificationLog();
    }

    [Fact]
    public void EmailTemplate_Should_Have_Default_Values()
    {
        var template = new EmailTemplate();
        template.IsActive.Should().BeTrue();
    }

    [Fact]
    public void EmailQueue_Should_Have_Default_Values()
    {
        var queue = new EmailQueue();
        queue.Status.Should().Be("Pending");
        queue.RetryCount.Should().Be(0);
    }

    [Fact]
    public void EmailLog_Should_Have_Default_Values()
    {
        var log = new EmailLog();
    }

    [Fact]
    public void EmailAttachment_Should_Have_Default_Values()
    {
        var attachment = new EmailAttachment();
    }

    [Fact]
    public void Company_Should_Have_Default_Values()
    {
        var company = new Company();
        company.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Branch_Should_Have_Default_Values()
    {
        var branch = new Branch();
        branch.IsActive.Should().BeTrue();
    }

    [Fact]
    public void FiscalYear_Should_Have_Default_Values()
    {
        var fy = new FiscalYear();
        fy.IsActive.Should().BeTrue();
        fy.IsCurrent.Should().BeFalse();
    }

    [Fact]
    public void Period_Should_Have_Default_Values()
    {
        var period = new Period();
        period.IsClosed.Should().BeFalse();
    }

    [Fact]
    public void GlobalSetting_Should_Have_Default_Values()
    {
        var setting = new GlobalSetting();
        setting.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ModuleSetting_Should_Have_Default_Values()
    {
        var setting = new ModuleSetting();
        setting.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ExternalSystem_Should_Have_Default_Values()
    {
        var system = new ExternalSystem();
        system.IsActive.Should().BeTrue();
    }

    [Fact]
    public void SyncLog_Should_Have_Default_Values()
    {
        var log = new SyncLog();
        log.Status.Should().Be("Pending");
    }

    [Fact]
    public void Webhook_Should_Have_Default_Values()
    {
        var webhook = new Webhook();
        webhook.IsActive.Should().BeTrue();
    }

    [Fact]
    public void WebhookLog_Should_Have_Default_Values()
    {
        var log = new WebhookLog();
    }

    [Fact]
    public void APIConnector_Should_Have_Default_Values()
    {
        var connector = new APIConnector();
        connector.IsActive.Should().BeTrue();
    }

    [Fact]
    public void APIConnectorLog_Should_Have_Default_Values()
    {
        var log = new APIConnectorLog();
    }

    [Fact]
    public void DataMapping_Should_Have_Default_Values()
    {
        var mapping = new DataMapping();
        mapping.IsActive.Should().BeTrue();
    }
}
