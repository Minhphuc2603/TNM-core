namespace WS.Authorization
{
    /// <summary>
    /// Defines string constants for application's permission names.
    /// <see cref="AppAuthorizationProvider"/> for permission definitions.
    /// </summary>
    public static class AppPermissions
    {

        #region Setting

        public const string Pages_Settings = "Pages.Settings";

        public const string Pages_Settings_SystemParameters = "Pages.Settings.SystemParameters";
        public const string Pages_Settings_SystemParameters_Create = "Pages.Settings.SystemParameters.Create";
        public const string Pages_Settings_SystemParameters_Edit = "Pages.Settings.SystemParameters.Edit";
        public const string Pages_Settings_SystemParameters_Delete = "Pages.Settings.SystemParameters.Delete";

        public const string Pages_Settings_OrganizationUnits = "Pages.Settings.OrganizationUnits";
        public const string Pages_Settings_OrganizationUnits_ManageOrganizationTree = "Pages.Settings.OrganizationUnits.ManageOrganizationTree";
        //public const string Pages_Settings_OrganizationUnits_ManageMembers = "Pages.Settings.OrganizationUnits.ManageMembers";
        //public const string Pages_Settings_OrganizationUnits_ManageRoles = "Pages.Settings.OrganizationUnits.ManageRoles";

        public const string Pages_Settings_NotifiSettings = "Pages.Settings.NotifiSettings";
        public const string Pages_Settings_NotifiSettings_Create = "Pages.Settings.NotifiSettings.Create";
        public const string Pages_Settings_NotifiSettings_Edit = "Pages.Settings.NotifiSettings.Edit";

        public const string Pages_Settings_Roles = "Pages.Settings.Roles";
        public const string Pages_Settings_Roles_Create = "Pages.Settings.Roles.Create";
        public const string Pages_Settings_Roles_Edit = "Pages.Settings.Roles.Edit";
        public const string Pages_Settings_Roles_Delete = "Pages.Settings.Roles.Delete";

        public const string Pages_Settings_CategoryGroups = "Pages.Settings.CategoryGroups";
        public const string Pages_Settings_CategoryGroups_Create = "Pages.Settings.CategoryGroups.Create";
        public const string Pages_Settings_CategoryGroups_Edit = "Pages.Settings.CategoryGroups.Edit";
        public const string Pages_Settings_CategoryGroups_Delete = "Pages.Settings.CategoryGroups.Delete";

        #endregion

        #region Original Permisson
        //COMMON PERMISSIONS (FOR BOTH OF TENANTS AND HOST)

        public const string Pages = "Pages";

        public const string Pages_DemoUiComponents = "Pages.DemoUiComponents";
        public const string Pages_Administration = "Pages.Administration";

        public const string Pages_Products = "Pages.Products";
        public const string Pages_Products_Create = "Pages.Products.Create";
        public const string Pages_Products_Edit = "Pages.Products.Edit";
        public const string Pages_Products_Delete = "Pages.Products.Delete";


        public const string Pages_Settings_Users = "Pages.Settings.Users";
        public const string Pages_Settings_Users_Create = "Pages.Settings.Users.Create";
        public const string Pages_Settings_Users_Edit = "Pages.Settings.Users.Edit";
        public const string Pages_Settings_Users_Delete = "Pages.Settings.Users.Delete";
        public const string Pages_Settings_Users_ChangePermissions = "Pages.Settings.Users.ChangePermissions";
        public const string Pages_Settings_Users_Impersonation = "Pages.Settings.Users.Impersonation";
        public const string Pages_Settings_Users_Unlock = "Pages.Settings.Users.Unlock";

        public const string Pages_Administration_Languages = "Pages.Administration.Languages";
        public const string Pages_Administration_Languages_Create = "Pages.Administration.Languages.Create";
        public const string Pages_Administration_Languages_Edit = "Pages.Administration.Languages.Edit";
        public const string Pages_Administration_Languages_Delete = "Pages.Administration.Languages.Delete";
        public const string Pages_Administration_Languages_ChangeTexts = "Pages.Administration.Languages.ChangeTexts";
        public const string Pages_Administration_Languages_ChangeDefaultLanguage = "Pages.Administration.Languages.ChangeDefaultLanguage";

        public const string Pages_Administration_AuditLogs = "Pages.Administration.AuditLogs";


        public const string Pages_Administration_HangfireDashboard = "Pages.Administration.HangfireDashboard";

        public const string Pages_Administration_UiCustomization = "Pages.Administration.UiCustomization";

        public const string Pages_Administration_WebhookSubscription = "Pages.Administration.WebhookSubscription";
        public const string Pages_Administration_WebhookSubscription_Create = "Pages.Administration.WebhookSubscription.Create";
        public const string Pages_Administration_WebhookSubscription_Edit = "Pages.Administration.WebhookSubscription.Edit";
        public const string Pages_Administration_WebhookSubscription_ChangeActivity = "Pages.Administration.WebhookSubscription.ChangeActivity";
        public const string Pages_Administration_WebhookSubscription_Detail = "Pages.Administration.WebhookSubscription.Detail";
        public const string Pages_Administration_Webhook_ListSendAttempts = "Pages.Administration.Webhook.ListSendAttempts";
        public const string Pages_Administration_Webhook_ResendWebhook = "Pages.Administration.Webhook.ResendWebhook";

        public const string Pages_Administration_DynamicProperties = "Pages.Administration.DynamicProperties";
        public const string Pages_Administration_DynamicProperties_Create = "Pages.Administration.DynamicProperties.Create";
        public const string Pages_Administration_DynamicProperties_Edit = "Pages.Administration.DynamicProperties.Edit";
        public const string Pages_Administration_DynamicProperties_Delete = "Pages.Administration.DynamicProperties.Delete";

        public const string Pages_Administration_DynamicPropertyValue = "Pages.Administration.DynamicPropertyValue";
        public const string Pages_Administration_DynamicPropertyValue_Create = "Pages.Administration.DynamicPropertyValue.Create";
        public const string Pages_Administration_DynamicPropertyValue_Edit = "Pages.Administration.DynamicPropertyValue.Edit";
        public const string Pages_Administration_DynamicPropertyValue_Delete = "Pages.Administration.DynamicPropertyValue.Delete";

        public const string Pages_Administration_DynamicEntityProperties = "Pages.Administration.DynamicEntityProperties";
        public const string Pages_Administration_DynamicEntityProperties_Create = "Pages.Administration.DynamicEntityProperties.Create";
        public const string Pages_Administration_DynamicEntityProperties_Edit = "Pages.Administration.DynamicEntityProperties.Edit";
        public const string Pages_Administration_DynamicEntityProperties_Delete = "Pages.Administration.DynamicEntityProperties.Delete";

        public const string Pages_Administration_DynamicEntityPropertyValue = "Pages.Administration.DynamicEntityPropertyValue";
        public const string Pages_Administration_DynamicEntityPropertyValue_Create = "Pages.Administration.DynamicEntityPropertyValue.Create";
        public const string Pages_Administration_DynamicEntityPropertyValue_Edit = "Pages.Administration.DynamicEntityPropertyValue.Edit";
        public const string Pages_Administration_DynamicEntityPropertyValue_Delete = "Pages.Administration.DynamicEntityPropertyValue.Delete";
        //TENANT-SPECIFIC PERMISSIONS

        public const string Pages_Tenant_Dashboard = "Pages.Tenant.Dashboard";

        public const string Pages_Administration_Tenant_Settings = "Pages.Administration.Tenant.Settings";

        public const string Pages_Administration_Tenant_SubscriptionManagement = "Pages.Administration.Tenant.SubscriptionManagement";

        //HOST-SPECIFIC PERMISSIONS

        public const string Pages_Editions = "Pages.Editions";
        public const string Pages_Editions_Create = "Pages.Editions.Create";
        public const string Pages_Editions_Edit = "Pages.Editions.Edit";
        public const string Pages_Editions_Delete = "Pages.Editions.Delete";
        public const string Pages_Editions_MoveTenantsToAnotherEdition = "Pages.Editions.MoveTenantsToAnotherEdition";

        public const string Pages_Tenants = "Pages.Tenants";
        public const string Pages_Tenants_Create = "Pages.Tenants.Create";
        public const string Pages_Tenants_Edit = "Pages.Tenants.Edit";
        public const string Pages_Tenants_ChangeFeatures = "Pages.Tenants.ChangeFeatures";
        public const string Pages_Tenants_Delete = "Pages.Tenants.Delete";
        public const string Pages_Tenants_Impersonation = "Pages.Tenants.Impersonation";

        public const string Pages_Administration_Host_Maintenance = "Pages.Administration.Host.Maintenance";
        public const string Pages_Administration_Host_Settings = "Pages.Administration.Host.Settings";
        public const string Pages_Administration_Host_Dashboard = "Pages.Administration.Host.Dashboard";

        #endregion

    }
}