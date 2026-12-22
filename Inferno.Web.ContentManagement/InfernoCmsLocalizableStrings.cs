namespace Inferno.Web.ContentManagement;

/// <summary>Catalog keys for CMS text. Each value is a resource key, not the text shown to a visitor.</summary>
public static class InfernoCmsLocalizableStrings
{
    public static class Blog
    {
        public const string Categories = "Inferno.Web.ContentManagement/Blog.Categories";
        public const string ManageBlog = "Inferno.Web.ContentManagement/Blog.ManageBlog";
        public const string PostedByXOnX = "Inferno.Web.ContentManagement/Blog.PostedByXOnX";
        public const string Posts = "Inferno.Web.ContentManagement/Blog.Posts";
        public const string Tags = "Inferno.Web.ContentManagement/Blog.Tags";
        public const string Title = "Inferno.Web.ContentManagement/Blog.Title";

        public static class CategoryModel
        {
            public const string Name = "Inferno.Web.ContentManagement/Blog.CategoryModel.Name";
            public const string UrlSlug = "Inferno.Web.ContentManagement/Blog.CategoryModel.UrlSlug";
        }

        public static class PostModel
        {
            public const string CategoryId = "Inferno.Web.ContentManagement/Blog.PostModel.CategoryId";
            public const string DateCreatedUtc = "Inferno.Web.ContentManagement/Blog.PostModel.DateCreatedUtc";
            public const string ExternalLink = "Inferno.Web.ContentManagement/Blog.PostModel.ExternalLink";
            public const string FullDescription = "Inferno.Web.ContentManagement/Blog.PostModel.FullDescription";
            public const string Headline = "Inferno.Web.ContentManagement/Blog.PostModel.Headline";
            public const string MetaDescription = "Inferno.Web.ContentManagement/Blog.PostModel.MetaDescription";
            public const string MetaKeywords = "Inferno.Web.ContentManagement/Blog.PostModel.MetaKeywords";
            public const string ShortDescription = "Inferno.Web.ContentManagement/Blog.PostModel.ShortDescription";
            public const string Slug = "Inferno.Web.ContentManagement/Blog.PostModel.Slug";
            public const string TeaserImageUrl = "Inferno.Web.ContentManagement/Blog.PostModel.TeaserImageUrl";
            public const string UseExternalLink = "Inferno.Web.ContentManagement/Blog.PostModel.UseExternalLink";
        }

        public static class TagModel
        {
            public const string Name = "Inferno.Web.ContentManagement/Blog.TagModel.Name";
            public const string UrlSlug = "Inferno.Web.ContentManagement/Blog.TagModel.UrlSlug";
        }
    }

    public static class ContentBlocks
    {
        public const string AllZones = "Inferno.Web.ContentManagement/ContentBlocks.AllZones";
        public const string BlockSettings = "Inferno.Web.ContentManagement/ContentBlocks.BlockSettings";
        public const string ChooseBlockType = "Inferno.Web.ContentManagement/ContentBlocks.ChooseBlockType";
        public const string ChooseZone = "Inferno.Web.ContentManagement/ContentBlocks.ChooseZone";
        public const string CreateAndConfigure = "Inferno.Web.ContentManagement/ContentBlocks.CreateAndConfigure";
        public const string CustomTemplateHint = "Inferno.Web.ContentManagement/ContentBlocks.CustomTemplateHint";
        public const string Description = "Inferno.Web.ContentManagement/ContentBlocks.Description";
        public const string EmptyDescription = "Inferno.Web.ContentManagement/ContentBlocks.EmptyDescription";
        public const string EmptyTitle = "Inferno.Web.ContentManagement/ContentBlocks.EmptyTitle";
        public const string ManageContentBlocks = "Inferno.Web.ContentManagement/ContentBlocks.ManageContentBlocks";
        public const string NewBlock = "Inferno.Web.ContentManagement/ContentBlocks.NewBlock";
        public const string NoSettings = "Inferno.Web.ContentManagement/ContentBlocks.NoSettings";
        public const string SettingsAfterCreate = "Inferno.Web.ContentManagement/ContentBlocks.SettingsAfterCreate";
        public const string ZeroMeansAll = "Inferno.Web.ContentManagement/ContentBlocks.ZeroMeansAll";
        public const string ZoneHint = "Inferno.Web.ContentManagement/ContentBlocks.ZoneHint";
        public const string ManageZones = "Inferno.Web.ContentManagement/ContentBlocks.ManageZones";
        public const string Title = "Inferno.Web.ContentManagement/ContentBlocks.Title";
        public const string Zones = "Inferno.Web.ContentManagement/ContentBlocks.Zones";
        public const string CategoriesBlockName = "Inferno.Web.ContentManagement/ContentBlocks.CategoriesBlockName";
        public const string FilteredPostsBlockName = "Inferno.Web.ContentManagement/ContentBlocks.FilteredPostsBlockName";
        public const string FormBlockName = "Inferno.Web.ContentManagement/ContentBlocks.FormBlockName";
        public const string HtmlBlockName = "Inferno.Web.ContentManagement/ContentBlocks.HtmlBlockName";
        public const string LanguageSwitchName = "Inferno.Web.ContentManagement/ContentBlocks.LanguageSwitchName";
        public const string LastNPostsBlockName = "Inferno.Web.ContentManagement/ContentBlocks.LastNPostsBlockName";
        public const string NewsletterBlockName = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterBlockName";
        public const string NewsletterNoSettings = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterNoSettings";
        public const string StyleList = "Inferno.Web.ContentManagement/ContentBlocks.StyleList";
        public const string StyleNavbar = "Inferno.Web.ContentManagement/ContentBlocks.StyleNavbar";
        public const string StyleSelect = "Inferno.Web.ContentManagement/ContentBlocks.StyleSelect";
        public const string TagCloudBlockName = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlockName";
        public const string VideoBlockName = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlockName";
        public const string ZoneInUseFormat = "Inferno.Web.ContentManagement/ContentBlocks.ZoneInUseFormat";
        public const string BackToPages = "Inferno.Web.ContentManagement/ContentBlocks.BackToPages";
        public const string ChooseLanguage = "Inferno.Web.ContentManagement/ContentBlocks.ChooseLanguage";
        public const string DefaultContentNote = "Inferno.Web.ContentManagement/ContentBlocks.DefaultContentNote";
        public const string NewZone = "Inferno.Web.ContentManagement/ContentBlocks.NewZone";
        public const string NoLanguages = "Inferno.Web.ContentManagement/ContentBlocks.NoLanguages";
        public const string NoZones = "Inferno.Web.ContentManagement/ContentBlocks.NoZones";
        public const string PageBlocks = "Inferno.Web.ContentManagement/ContentBlocks.PageBlocks";
        public const string PageBlocksDescription = "Inferno.Web.ContentManagement/ContentBlocks.PageBlocksDescription";
        public const string PageBlocksTitleFormat = "Inferno.Web.ContentManagement/ContentBlocks.PageBlocksTitleFormat";
        public const string RemoveTranslation = "Inferno.Web.ContentManagement/ContentBlocks.RemoveTranslation";
        public const string TranslateBlock = "Inferno.Web.ContentManagement/ContentBlocks.TranslateBlock";
        public const string TranslationHint = "Inferno.Web.ContentManagement/ContentBlocks.TranslationHint";
        public const string TranslationLanguage = "Inferno.Web.ContentManagement/ContentBlocks.TranslationLanguage";
        public const string TranslationRemoved = "Inferno.Web.ContentManagement/ContentBlocks.TranslationRemoved";
        public const string TranslationSaved = "Inferno.Web.ContentManagement/ContentBlocks.TranslationSaved";
        public const string TranslationsTitleFormat = "Inferno.Web.ContentManagement/ContentBlocks.TranslationsTitleFormat";
        public const string TranslatedInto = "Inferno.Web.ContentManagement/ContentBlocks.TranslatedInto";
        public const string ZoneBlockCount = "Inferno.Web.ContentManagement/ContentBlocks.ZoneBlockCount";
        public const string ZoneName = "Inferno.Web.ContentManagement/ContentBlocks.ZoneName";
        public const string ZonesDescription = "Inferno.Web.ContentManagement/ContentBlocks.ZonesDescription";
        public const string ZoneRenameHint = "Inferno.Web.ContentManagement/ContentBlocks.ZoneRenameHint";

        #region Blog

        public static class AllPostsBlock
        {
            public const string AllPosts = "Inferno.Web.ContentManagement/ContentBlocks.AllPostsBlock.AllPosts";
            public const string CategoryId = "Inferno.Web.ContentManagement/ContentBlocks.AllPostsBlock.CategoryId";
            public const string FilterType = "Inferno.Web.ContentManagement/ContentBlocks.AllPostsBlock.FilterType";
            public const string TagId = "Inferno.Web.ContentManagement/ContentBlocks.AllPostsBlock.TagId";
        }

        public static class CategoriesBlock
        {
            public const string NumberOfCategories = "Inferno.Web.ContentManagement/ContentBlocks.CategoriesBlock.NumberOfCategories";
        }

        public static class LastNPostsBlock
        {
            public const string NumberOfEntries = "Inferno.Web.ContentManagement/ContentBlocks.LastNPostsBlock.NumberOfEntries";
        }

        public static class TagCloudBlock
        {
            //public const string Width = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Width";
            //public const string WidthUnit = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.WidthUnit";
            //public const string Height = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Height";
            //public const string HeightUnit = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.HeightUnit";
            //public const string CenterX = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.CenterX";
            //public const string CenterY = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.CenterY";
            public const string Appearance = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Appearance";
            public const string AutoResize = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.AutoResize";
            public const string Layout = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Layout";

            public const string Steps = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Steps";
            public const string ClassPattern = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.ClassPattern";
            public const string AfterCloudRender = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.AfterCloudRender";
            public const string Delay = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Delay";
            public const string Shape = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Shape";
            public const string RemoveOverflowing = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.RemoveOverflowing";
            public const string EncodeURI = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.EncodeURI";
            public const string Colors = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.Colors";
            public const string FontSizeFrom = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.FontSizeFrom";
            public const string FontSizeTo = "Inferno.Web.ContentManagement/ContentBlocks.TagCloudBlock.FontSizeTo";
        }

        #endregion Blog

        public static class FormBlock
        {
            public static class HelpText
            {
                public const string EmailAddress = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.HelpText.EmailAddress";
                public const string FormUrl = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.HelpText.FormUrl";
            }

            public const string EmailAddress = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.EmailAddress";
            public const string FormUrl = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.FormUrl";
            public const string HtmlTemplate = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.HtmlTemplate";
            public const string PleaseEnterCaptcha = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.PleaseEnterCaptcha";
            public const string PleaseEnterCorrectCaptcha = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.PleaseEnterCorrectCaptcha";
            public const string RedirectUrl = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.RedirectUrl";
            public const string SaveResultIfNotRedirectPleaseClick = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.SaveResultIfNotRedirectPleaseClick";
            public const string SaveResultRedirect = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.SaveResultRedirect";
            public const string Submission = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.Submission";
            public const string ThankYouMessage = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.ThankYouMessage";
            public const string UseAjax = "Inferno.Web.ContentManagement/ContentBlocks.FormBlock.UseAjax";
        }

        public static class HtmlBlock
        {
            public static class HelpText
            {
                public const string BodyContent = "Inferno.Web.ContentManagement/ContentBlocks.HtmlBlock.HelpText.BodyContent";
                public const string Script = "Inferno.Web.ContentManagement/ContentBlocks.HtmlBlock.HelpText.Script";
            }

            public const string BodyContent = "Inferno.Web.ContentManagement/ContentBlocks.HtmlBlock.BodyContent";
            public const string Script = "Inferno.Web.ContentManagement/ContentBlocks.HtmlBlock.Script";
        }

        public static class LanguageSwitchBlock
        {
            public const string CustomTemplatePath = "Inferno.Web.ContentManagement/ContentBlocks.LanguageSwitchBlock.CustomTemplatePath";
            public const string IncludeInvariant = "Inferno.Web.ContentManagement/ContentBlocks.LanguageSwitchBlock.IncludeInvariant";
            public const string InvariantText = "Inferno.Web.ContentManagement/ContentBlocks.LanguageSwitchBlock.InvariantText";
            public const string Style = "Inferno.Web.ContentManagement/ContentBlocks.LanguageSwitchBlock.Style";
            public const string UseUrlPrefix = "Inferno.Web.ContentManagement/ContentBlocks.LanguageSwitchBlock.UseUrlPrefix";
        }

        public static class Model
        {
            public const string BlockType = "Inferno.Web.ContentManagement/ContentBlocks.Model.BlockType";
            public const string CustomTemplatePath = "Inferno.Web.ContentManagement/ContentBlocks.Model.CustomTemplatePath";
            public const string IsEnabled = "Inferno.Web.ContentManagement/ContentBlocks.Model.IsEnabled";
            public const string Order = "Inferno.Web.ContentManagement/ContentBlocks.Model.Order";
            public const string Title = "Inferno.Web.ContentManagement/ContentBlocks.Model.Title";
            public const string ZoneId = "Inferno.Web.ContentManagement/ContentBlocks.Model.ZoneId";
        }

        public static class NewsletterSubscriptionBlock
        {
            public const string Email = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterSubscriptionBlock.Email";
            public const string EmailPlaceholder = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterSubscriptionBlock.EmailPlaceholder";
            public const string Name = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterSubscriptionBlock.Name";
            public const string NamePlaceholder = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterSubscriptionBlock.NamePlaceholder";
            public const string SignUpLabel = "Inferno.Web.ContentManagement/ContentBlocks.NewsletterSubscriptionBlock.SignUpLabel";
        }

        public static class VideoBlock
        {
            public const string AutomaticallyHideControls = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.AutomaticallyHideControls";
            public const string AutoPause = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.AutoPause";
            public const string AutoPlay = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.AutoPlay";
            public const string ClickToPlay = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ClickToPlay";
            public const string ControlId = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ControlId";
            public const string Controls = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Controls";
            public const string ControlsList = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ControlsList";
            public const string DisableContextMenu = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.DisableContextMenu";
            public const string InvertTime = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.InvertTime";
            public const string Muted = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Muted";
            public const string Playback = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Playback";
            public const string Poster = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Poster";
            public const string Protection = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Protection";
            public const string ProtectionData = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ProtectionData";
            public const string ProtectionHttpRequestHeaders = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ProtectionHttpRequestHeaders";
            public const string ProtectionServerUrl = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ProtectionServerUrl";
            public const string ProtectionType = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ProtectionType";
            public const string Ratio = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Ratio";
            public const string ResetOnEnd = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.ResetOnEnd";
            public const string SeekTime = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.SeekTime";
            public const string Source = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Source";
            public const string StreamingLibrary = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.StreamingLibrary";
            public const string Volume = "Inferno.Web.ContentManagement/ContentBlocks.VideoBlock.Volume";
        }

        public static class ZoneModel
        {
            public const string Name = "Inferno.Web.ContentManagement/ContentBlocks.ZoneModel.Name";
        }
    }

    public static class Localization
    {
        public const string IsRTL = "Inferno.Web.ContentManagement/Localization.IsRTL";
        public const string Languages = "Inferno.Web.ContentManagement/Localization.Languages";
        public const string LocalizableStrings = "Inferno.Web.ContentManagement/Localization.LocalizableStrings";
        public const string Localize = "Inferno.Web.ContentManagement/Localization.Localize";
        public const string ManageLanguages = "Inferno.Web.ContentManagement/Localization.ManageLanguages";
        public const string ManageLocalizableStrings = "Inferno.Web.ContentManagement/Localization.ManageLocalizableStrings";
        public const string SelectLanguage = "Inferno.Web.ContentManagement/Localization.SelectLanguage";
        public const string Title = "Inferno.Web.ContentManagement/Localization.Title";
        public const string Translate = "Inferno.Web.ContentManagement/Localization.Translate";
        public const string Translations = "Inferno.Web.ContentManagement/Localization.Translations";

        public static class LanguageModel
        {
            public const string CultureCode = "Inferno.Web.ContentManagement/Localization.LanguageModel.CultureCode";
            public const string IsEnabled = "Inferno.Web.ContentManagement/Localization.LanguageModel.IsEnabled";
            public const string IsRTL = "Inferno.Web.ContentManagement/Localization.LanguageModel.IsRTL";
            public const string Name = "Inferno.Web.ContentManagement/Localization.LanguageModel.Name";
            public const string SortOrder = "Inferno.Web.ContentManagement/Localization.LanguageModel.SortOrder";
        }

        public static class LocalizableStringModel
        {
            public const string InvariantValue = "Inferno.Web.ContentManagement/Localization.LocalizableStringModel.InvariantValue";
            public const string Key = "Inferno.Web.ContentManagement/Localization.LocalizableStringModel.Key";
            public const string LocalizedValue = "Inferno.Web.ContentManagement/Localization.LocalizableStringModel.LocalizedValue";
        }
    }

    public static class Media
    {
        public const string FileBrowserTitle = "Inferno.Web.ContentManagement/Media.FileBrowserTitle";
        public const string ManageMedia = "Inferno.Web.ContentManagement/Media.ManageMedia";
        public const string Title = "Inferno.Web.ContentManagement/Media.Title";
    }

    public static class Menus
    {
        public const string AddChild = "Inferno.Web.ContentManagement/Menus.AddChild";
        public const string CollapseAll = "Inferno.Web.ContentManagement/Menus.CollapseAll";
        public const string DeleteItemWithChildrenWarning = "Inferno.Web.ContentManagement/Menus.DeleteItemWithChildrenWarning";
        public const string DeleteWarning = "Inferno.Web.ContentManagement/Menus.DeleteWarning";
        public const string Description = "Inferno.Web.ContentManagement/Menus.Description";
        public const string EmptyItemsTitle = "Inferno.Web.ContentManagement/Menus.EmptyItemsTitle";
        public const string EmptyTitle = "Inferno.Web.ContentManagement/Menus.EmptyTitle";
        public const string ExpandAll = "Inferno.Web.ContentManagement/Menus.ExpandAll";
        public const string IsExternalUrl = "Inferno.Web.ContentManagement/Menus.IsExternalUrl";
        public const string IsExternalUrlHint = "Inferno.Web.ContentManagement/Menus.IsExternalUrlHint";
        public const string Items = "Inferno.Web.ContentManagement/Menus.Items";
        public const string ItemsDescription = "Inferno.Web.ContentManagement/Menus.ItemsDescription";
        public const string NewMenu = "Inferno.Web.ContentManagement/Menus.NewMenu";
        public const string NoParent = "Inferno.Web.ContentManagement/Menus.NoParent";
        public const string ParentItem = "Inferno.Web.ContentManagement/Menus.ParentItem";
        public const string ShowSubmenu = "Inferno.Web.ContentManagement/Menus.ShowSubmenu";
        public const string UrlFilterHint = "Inferno.Web.ContentManagement/Menus.UrlFilterHint";
        public const string ManageMenuItems = "Inferno.Web.ContentManagement/Menus.ManageMenuItems";
        public const string ManageMenus = "Inferno.Web.ContentManagement/Menus.ManageMenus";
        public const string MenuItems = "Inferno.Web.ContentManagement/Menus.MenuItems";
        public const string NewItem = "Inferno.Web.ContentManagement/Menus.NewItem";
        public const string Title = "Inferno.Web.ContentManagement/Menus.Title";

        public static class MenuItemModel
        {
            public const string CssClass = "Inferno.Web.ContentManagement/Menus.MenuItemModel.CssClass";
            public const string Description = "Inferno.Web.ContentManagement/Menus.MenuItemModel.Description";
            public const string Enabled = "Inferno.Web.ContentManagement/Menus.MenuItemModel.Enabled";
            public const string Position = "Inferno.Web.ContentManagement/Menus.MenuItemModel.Position";
            public const string Text = "Inferno.Web.ContentManagement/Menus.MenuItemModel.Text";
            public const string Url = "Inferno.Web.ContentManagement/Menus.MenuItemModel.Url";
        }

        public static class MenuModel
        {
            public const string Name = "Inferno.Web.ContentManagement/Menus.MenuModel.Name";
            public const string UrlFilter = "Inferno.Web.ContentManagement/Menus.MenuModel.UrlFilter";
        }
    }

    public static class Messages
    {
        public const string CircularRelationshipError = "Inferno.Web.ContentManagement/Messages.CircularRelationshipError";
        public const string ConfirmClearLocalizableStrings = "Inferno.Web.ContentManagement/Messages.ConfirmClearLocalizableStrings";
        public const string GetTranslationError = "Inferno.Web.ContentManagement/Messages.GetTranslationError";
        public const string UpdateTranslationError = "Inferno.Web.ContentManagement/Messages.UpdateTranslationError";
        public const string UpdateTranslationSuccess = "Inferno.Web.ContentManagement/Messages.UpdateTranslationSuccess";
    }

    public static class Navigation
    {
        public const string CMS = "Inferno.Web.ContentManagement/Navigation.CMS";
    }

    public static class Newsletters
    {
        public const string CountFormat = "Inferno.Web.ContentManagement/Newsletters.CountFormat";
        public const string Description = "Inferno.Web.ContentManagement/Newsletters.Description";
        public const string EmptyDescription = "Inferno.Web.ContentManagement/Newsletters.EmptyDescription";
        public const string EmptyTitle = "Inferno.Web.ContentManagement/Newsletters.EmptyTitle";
        public const string ExportToCSV = "Inferno.Web.ContentManagement/Newsletters.ExportToCSV";
        public const string Subscribers = "Inferno.Web.ContentManagement/Newsletters.Subscribers";
        public const string SuccessfullySignedUp = "Inferno.Web.ContentManagement/Newsletters.SuccessfullySignedUp";
        public const string Title = "Inferno.Web.ContentManagement/Newsletters.Title";
        public const string Unsubscribe = "Inferno.Web.ContentManagement/Newsletters.Unsubscribe";
        public const string Unsubscribed = "Inferno.Web.ContentManagement/Newsletters.Unsubscribed";
        public const string UnsubscribeTitleFormat = "Inferno.Web.ContentManagement/Newsletters.UnsubscribeTitleFormat";
        public const string UnsubscribeWarning = "Inferno.Web.ContentManagement/Newsletters.UnsubscribeWarning";
    }

    public static class Messaging
    {
        public const string Title = "Inferno.Web.ContentManagement/Messaging.Title";
        public const string MessageTemplates = "Inferno.Web.ContentManagement/Messaging.MessageTemplates";
        public const string QueuedEmails = "Inferno.Web.ContentManagement/Messaging.QueuedEmails";
        public const string AllEmails = "Inferno.Web.ContentManagement/Messaging.AllEmails";
        public const string BodyUnavailable = "Inferno.Web.ContentManagement/Messaging.BodyUnavailable";
        public const string Created = "Inferno.Web.ContentManagement/Messaging.Created";
        public const string CreateAndDesign = "Inferno.Web.ContentManagement/Messaging.CreateAndDesign";
        public const string DeleteEmailWarning = "Inferno.Web.ContentManagement/Messaging.DeleteEmailWarning";
        public const string DeleteWarning = "Inferno.Web.ContentManagement/Messaging.DeleteWarning";
        public const string DesignAfterCreate = "Inferno.Web.ContentManagement/Messaging.DesignAfterCreate";
        public const string DesignMessage = "Inferno.Web.ContentManagement/Messaging.DesignMessage";
        public const string EmptyDescription = "Inferno.Web.ContentManagement/Messaging.EmptyDescription";
        public const string EmptyTitle = "Inferno.Web.ContentManagement/Messaging.EmptyTitle";
        public const string Enabled = "Inferno.Web.ContentManagement/Messaging.Enabled";
        public const string EnabledHint = "Inferno.Web.ContentManagement/Messaging.EnabledHint";
        public const string From = "Inferno.Web.ContentManagement/Messaging.From";
        public const string Name = "Inferno.Web.ContentManagement/Messaging.Name";
        public const string NewTemplate = "Inferno.Web.ContentManagement/Messaging.NewTemplate";
        public const string QueueDescription = "Inferno.Web.ContentManagement/Messaging.QueueDescription";
        public const string QueueEmpty = "Inferno.Web.ContentManagement/Messaging.QueueEmpty";
        public const string QueueEmptyDescription = "Inferno.Web.ContentManagement/Messaging.QueueEmptyDescription";
        public const string Refresh = "Inferno.Web.ContentManagement/Messaging.Refresh";
        public const string Retrying = "Inferno.Web.ContentManagement/Messaging.Retrying";
        public const string Sent = "Inferno.Web.ContentManagement/Messaging.Sent";
        public const string Status = "Inferno.Web.ContentManagement/Messaging.Status";
        public const string Subject = "Inferno.Web.ContentManagement/Messaging.Subject";
        public const string TemplateNotFound = "Inferno.Web.ContentManagement/Messaging.TemplateNotFound";
        public const string TemplatesDescription = "Inferno.Web.ContentManagement/Messaging.TemplatesDescription";
        public const string To = "Inferno.Web.ContentManagement/Messaging.To";
        public const string Tokens = "Inferno.Web.ContentManagement/Messaging.Tokens";
        public const string TokensHelp = "Inferno.Web.ContentManagement/Messaging.TokensHelp";
        public const string TokensHint = "Inferno.Web.ContentManagement/Messaging.TokensHint";
        public const string AddToken = "Inferno.Web.ContentManagement/Messaging.AddToken";
        public const string RemoveToken = "Inferno.Web.ContentManagement/Messaging.RemoveToken";
        public const string TriesFormat = "Inferno.Web.ContentManagement/Messaging.TriesFormat";
        public const string ViewMessage = "Inferno.Web.ContentManagement/Messaging.ViewMessage";
        public const string Waiting = "Inferno.Web.ContentManagement/Messaging.Waiting";
    }

    public static class Pages
    {
        public const string History = "Inferno.Web.ContentManagement/Pages.History";
        public const string ManagePages = "Inferno.Web.ContentManagement/Pages.ManagePages";
        public const string Page = "Inferno.Web.ContentManagement/Pages.Page";
        public const string PageHistory = "Inferno.Web.ContentManagement/Pages.PageHistory";
        public const string PageHistoryRestoreConfirm = "Inferno.Web.ContentManagement/Pages.PageHistoryRestoreConfirm";
        public const string PageHistoryRestoreError = "Inferno.Web.ContentManagement/Pages.PageHistoryRestoreError";
        public const string PageHistoryRestoreSuccess = "Inferno.Web.ContentManagement/Pages.PageHistoryRestoreSuccess";
        public const string Preview = "Inferno.Web.ContentManagement/Pages.Preview";
        public const string PreviewNotice = "Inferno.Web.ContentManagement/Pages.PreviewNotice";
        public const string Restore = "Inferno.Web.ContentManagement/Pages.Restore";
        public const string RestoreVersion = "Inferno.Web.ContentManagement/Pages.RestoreVersion";
        public const string SelectPageToBeginEdit = "Inferno.Web.ContentManagement/Pages.SelectPageToBeginEdit";
        public const string Tags = "Inferno.Web.ContentManagement/Pages.Tags";
        public const string Title = "Inferno.Web.ContentManagement/Pages.Title";
        public const string Translations = "Inferno.Web.ContentManagement/Pages.Translations";
        public const string Versions = "Inferno.Web.ContentManagement/Pages.Versions";

        public const string CannotDeleteOnlyVersion = "Inferno.Web.ContentManagement/Pages.CannotDeleteOnlyVersion";
        public const string Design = "Inferno.Web.ContentManagement/Pages.Design";
        public const string DesignContent = "Inferno.Web.ContentManagement/Pages.DesignContent";
        public const string PagesIntro = "Inferno.Web.ContentManagement/Pages.PagesIntro";
        public const string SettingsIntro = "Inferno.Web.ContentManagement/Pages.SettingsIntro";
        public const string Publish = "Inferno.Web.ContentManagement/Pages.Publish";
        public const string SwitchToDraft = "Inferno.Web.ContentManagement/Pages.SwitchToDraft";
        public const string SwitchedOff = "Inferno.Web.ContentManagement/Pages.SwitchedOff";
        public const string EditContent = "Inferno.Web.ContentManagement/Pages.EditContent";
        public const string CreateAndDesign = "Inferno.Web.ContentManagement/Pages.CreateAndDesign";
        public const string NewPage = "Inferno.Web.ContentManagement/Pages.NewPage";
        public const string NewPageIntro = "Inferno.Web.ContentManagement/Pages.NewPageIntro";
        public const string AccessDenied = "Inferno.Web.ContentManagement/Pages.AccessDenied";
        public const string Address = "Inferno.Web.ContentManagement/Pages.Address";
        public const string LastEdited = "Inferno.Web.ContentManagement/Pages.LastEdited";
        public const string Language = "Inferno.Web.ContentManagement/Pages.Language";
        public const string DefaultLanguage = "Inferno.Web.ContentManagement/Pages.DefaultLanguage";
        public const string Published = "Inferno.Web.ContentManagement/Pages.Published";
        public const string Draft = "Inferno.Web.ContentManagement/Pages.Draft";
        public const string NoContentYet = "Inferno.Web.ContentManagement/Pages.NoContentYet";
        public const string PublishedHelp = "Inferno.Web.ContentManagement/Pages.PublishedHelp";
        public const string VisitorDetails = "Inferno.Web.ContentManagement/Pages.VisitorDetails";
        public const string VisitorDetailsIntro = "Inferno.Web.ContentManagement/Pages.VisitorDetailsIntro";
        public const string HistoryIntro = "Inferno.Web.ContentManagement/Pages.HistoryIntro";
        public const string HistoryEmpty = "Inferno.Web.ContentManagement/Pages.HistoryEmpty";
        public const string NoTranslationYet = "Inferno.Web.ContentManagement/Pages.NoTranslationYet";
        public const string CreateTranslation = "Inferno.Web.ContentManagement/Pages.CreateTranslation";
        public const string Translate = "Inferno.Web.ContentManagement/Pages.Translate";
        public const string TranslationsTitleFormat = "Inferno.Web.ContentManagement/Pages.TranslationsTitleFormat";
        public const string ChooseLanguage = "Inferno.Web.ContentManagement/Pages.ChooseLanguage";
        public const string NoLanguages = "Inferno.Web.ContentManagement/Pages.NoLanguages";
        public const string TranslationHint = "Inferno.Web.ContentManagement/Pages.TranslationHint";
        public const string RemoveTranslation = "Inferno.Web.ContentManagement/Pages.RemoveTranslation";
        public const string TranslationRemoved = "Inferno.Web.ContentManagement/Pages.TranslationRemoved";
        public const string SaveChanges = "Inferno.Web.ContentManagement/Pages.SaveChanges";
        public const string Saved = "Inferno.Web.ContentManagement/Pages.Saved";
        public const string PageNotFound = "Inferno.Web.ContentManagement/Pages.PageNotFound";
        public const string MetaTitle = "Inferno.Web.ContentManagement/Pages.MetaTitle";
        public const string MetaKeywords = "Inferno.Web.ContentManagement/Pages.MetaKeywords";
        public const string MetaDescription = "Inferno.Web.ContentManagement/Pages.MetaDescription";
        public const string AddSubPage = "Inferno.Web.ContentManagement/Pages.AddSubPage";
        public const string NewSubPageUnder = "Inferno.Web.ContentManagement/Pages.NewSubPageUnder";
        public const string ParentPage = "Inferno.Web.ContentManagement/Pages.ParentPage";
        public const string TopLevel = "Inferno.Web.ContentManagement/Pages.TopLevel";
        public const string SearchEngines = "Inferno.Web.ContentManagement/Pages.SearchEngines";
        public const string WhoCanSee = "Inferno.Web.ContentManagement/Pages.WhoCanSee";
        public const string WhoCanSeeHelp = "Inferno.Web.ContentManagement/Pages.WhoCanSeeHelp";
        public const string DeleteConfirm = "Inferno.Web.ContentManagement/Pages.DeleteConfirm";
        public const string DeleteConfirmWithSubPages = "Inferno.Web.ContentManagement/Pages.DeleteConfirmWithSubPages";
        public const string Deleted = "Inferno.Web.ContentManagement/Pages.Deleted";
        public const string SubPages = "Inferno.Web.ContentManagement/Pages.SubPages";
        public const string ErrorParentInvalid = "Inferno.Web.ContentManagement/Pages.ErrorParentInvalid";

        public const string ErrorNotAllowed = "Inferno.Web.ContentManagement/Pages.ErrorNotAllowed";
        public const string EmptyTitle = "Inferno.Web.ContentManagement/Pages.EmptyTitle";
        public const string HiddenFromMenus = "Inferno.Web.ContentManagement/Pages.HiddenFromMenus";
        public const string ViewOnSite = "Inferno.Web.ContentManagement/Pages.ViewOnSite";
        public const string ErrorNotFound = "Inferno.Web.ContentManagement/Pages.ErrorNotFound";
        public const string ErrorNameRequired = "Inferno.Web.ContentManagement/Pages.ErrorNameRequired";
        public const string ErrorTitleRequired = "Inferno.Web.ContentManagement/Pages.ErrorTitleRequired";
        public const string ErrorSlugRequired = "Inferno.Web.ContentManagement/Pages.ErrorSlugRequired";
        public const string ErrorSlugInUse = "Inferno.Web.ContentManagement/Pages.ErrorSlugInUse";
        public const string ErrorTranslationExists = "Inferno.Web.ContentManagement/Pages.ErrorTranslationExists";
        public const string ErrorSaveFailed = "Inferno.Web.ContentManagement/Pages.ErrorSaveFailed";

        public static class PageModel
        {
            public const string IsEnabled = "Inferno.Web.ContentManagement/Pages.PageModel.IsEnabled";
            public const string Name = "Inferno.Web.ContentManagement/Pages.PageModel.Name";
            public const string Order = "Inferno.Web.ContentManagement/Pages.PageModel.Order";
            public const string Roles = "Inferno.Web.ContentManagement/Pages.PageModel.Roles";
            public const string ShowOnMenus = "Inferno.Web.ContentManagement/Pages.PageModel.ShowOnMenus";
        }

        public static class PageVersionModel
        {
            public const string CultureCode = "Inferno.Web.ContentManagement/Pages.PageVersionModel.CultureCode";
            public const string DateCreated = "Inferno.Web.ContentManagement/Pages.PageVersionModel.DateCreated";
            public const string DateModified = "Inferno.Web.ContentManagement/Pages.PageVersionModel.DateModified";
            public const string IsDraft = "Inferno.Web.ContentManagement/Pages.PageVersionModel.IsDraft";
            public const string Slug = "Inferno.Web.ContentManagement/Pages.PageVersionModel.Slug";
            public const string Status = "Inferno.Web.ContentManagement/Pages.PageVersionModel.Status";
            public const string Title = "Inferno.Web.ContentManagement/Pages.PageVersionModel.Title";
        }
    }

    public static class Settings
    {
        public static class Blog
        {
            public const string RoleIds = "Inferno.Web.ContentManagement/Settings.Blog.RoleIds";
            public const string DateFormat = "Inferno.Web.ContentManagement/Settings.Blog.DateFormat";
            public const string ItemsPerPage = "Inferno.Web.ContentManagement/Settings.Blog.ItemsPerPage";
            public const string MenuPosition = "Inferno.Web.ContentManagement/Settings.Blog.MenuPosition";
            public const string PageTitle = "Inferno.Web.ContentManagement/Settings.Blog.PageTitle";
            public const string ShowOnMenus = "Inferno.Web.ContentManagement/Settings.Blog.ShowOnMenus";
            public const string LayoutPathOverride = "Inferno.Web.ContentManagement/Settings.Blog.LayoutPathOverride";
        }

        public static class Pages
        {
            public const string GroupName = "Inferno.Web.ContentManagement/Settings.Pages.GroupName";
            public const string NumberOfPageVersionsToKeep = "Inferno.Web.ContentManagement/Settings.Pages.NumberOfPageVersionsToKeep";
            public const string NumberOfPageVersionsToKeepHint = "Inferno.Web.ContentManagement/Settings.Pages.NumberOfPageVersionsToKeepHint";
        }
    }

    public static class Sitemap
    {
        public static class Model
        {
            public static class ChangeFrequencies
            {
                public const string Always = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Always";
                public const string Hourly = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Hourly";
                public const string Daily = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Daily";
                public const string Weekly = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Weekly";
                public const string Monthly = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Monthly";
                public const string Yearly = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Yearly";
                public const string Never = "Inferno.Web.ContentManagement/Sitemap.Model.ChangeFrequencies.Never";
            }

            public const string ChangeFrequency = "Inferno.Web.ContentManagement/SitemapModel.ChangeFrequency";
            public const string Id = "Inferno.Web.ContentManagement/SitemapModel.Id";
            public const string Location = "Inferno.Web.ContentManagement/SitemapModel.Location";
            public const string Priority = "Inferno.Web.ContentManagement/SitemapModel.Priority";
        }

        public const string ConfirmGenerateFile = "Inferno.Web.ContentManagement/Sitemap.ConfirmGenerateFile";
        public const string Description = "Inferno.Web.ContentManagement/Sitemap.Description";
        public const string EmptyDescription = "Inferno.Web.ContentManagement/Sitemap.EmptyDescription";
        public const string EmptyTitle = "Inferno.Web.ContentManagement/Sitemap.EmptyTitle";
        public const string GenerateFile = "Inferno.Web.ContentManagement/Sitemap.GenerateFile";
        public const string GenerateFileError = "Inferno.Web.ContentManagement/Sitemap.GenerateFileError";
        public const string GenerateFileSuccess = "Inferno.Web.ContentManagement/Sitemap.GenerateFileSuccess";
        public const string Title = "Inferno.Web.ContentManagement/Sitemap.Title";
        public const string ViewFile = "Inferno.Web.ContentManagement/Sitemap.ViewFile";
        public const string XMLSitemap = "Inferno.Web.ContentManagement/Sitemap.XMLSitemap";
    }

    public static class UserProfile
    {
        public static class Newsletter
        {
            public const string GroupName = "Inferno.Web.ContentManagement/UserProfile.Newsletter.GroupName";
            public const string SubscribeToNewsletters = "Inferno.Web.ContentManagement/UserProfile.Newsletter.SubscribeToNewsletters";
        }
    }

    public static class Dashboard
    {
        public const string Accounts = "Inferno.Web.ContentManagement/Dashboard.Accounts";
        public const string AccountsDescription = "Inferno.Web.ContentManagement/Dashboard.AccountsDescription";
        public const string AllAccountsFormat = "Inferno.Web.ContentManagement/Dashboard.AllAccountsFormat";
        public const string Analytics = "Inferno.Web.ContentManagement/Dashboard.Analytics";
        public const string AndMoreFormat = "Inferno.Web.ContentManagement/Dashboard.AndMoreFormat";
        public const string ArchivedFormat = "Inferno.Web.ContentManagement/Dashboard.ArchivedFormat";
        public const string AttentionDescription = "Inferno.Web.ContentManagement/Dashboard.AttentionDescription";
        public const string BlogOff = "Inferno.Web.ContentManagement/Dashboard.BlogOff";
        public const string CannotViewAccounts = "Inferno.Web.ContentManagement/Dashboard.CannotViewAccounts";
        public const string CannotViewPages = "Inferno.Web.ContentManagement/Dashboard.CannotViewPages";
        public const string CannotViewPagesOrPosts = "Inferno.Web.ContentManagement/Dashboard.CannotViewPagesOrPosts";
        public const string CannotViewPosts = "Inferno.Web.ContentManagement/Dashboard.CannotViewPosts";
        public const string ContentActivity = "Inferno.Web.ContentManagement/Dashboard.ContentActivity";
        public const string ContentActivityDescription = "Inferno.Web.ContentManagement/Dashboard.ContentActivityDescription";
        public const string ContentMix = "Inferno.Web.ContentManagement/Dashboard.ContentMix";
        public const string ContentMixDescription = "Inferno.Web.ContentManagement/Dashboard.ContentMixDescription";
        public const string ContentSection = "Inferno.Web.ContentManagement/Dashboard.ContentSection";
        public const string ContentUpdated = "Inferno.Web.ContentManagement/Dashboard.ContentUpdated";
        public const string CoverImageAlt = "Inferno.Web.ContentManagement/Dashboard.CoverImageAlt";
        public const string DraftPages = "Inferno.Web.ContentManagement/Dashboard.DraftPages";
        public const string DraftPosts = "Inferno.Web.ContentManagement/Dashboard.DraftPosts";
        public const string Drafts = "Inferno.Web.ContentManagement/Dashboard.Drafts";
        public const string DraftsDetailFormat = "Inferno.Web.ContentManagement/Dashboard.DraftsDetailFormat";
        public const string DraftStaleFormat = "Inferno.Web.ContentManagement/Dashboard.DraftStaleFormat";
        public const string HasUnpublishedChanges = "Inferno.Web.ContentManagement/Dashboard.HasUnpublishedChanges";
        public const string Locked = "Inferno.Web.ContentManagement/Dashboard.Locked";
        public const string MissingMetaDescription = "Inferno.Web.ContentManagement/Dashboard.MissingMetaDescription";
        public const string MissingSeoTitle = "Inferno.Web.ContentManagement/Dashboard.MissingSeoTitle";
        public const string NeedsAttention = "Inferno.Web.ContentManagement/Dashboard.NeedsAttention";
        public const string NoAccounts = "Inferno.Web.ContentManagement/Dashboard.NoAccounts";
        public const string NoAdminSections = "Inferno.Web.ContentManagement/Dashboard.NoAdminSections";
        public const string NoContent = "Inferno.Web.ContentManagement/Dashboard.NoContent";
        public const string NoRecentEdits = "Inferno.Web.ContentManagement/Dashboard.NoRecentEdits";
        public const string NoRoles = "Inferno.Web.ContentManagement/Dashboard.NoRoles";
        public const string NoScheduledPosts = "Inferno.Web.ContentManagement/Dashboard.NoScheduledPosts";
        public const string NothingNeedsAttention = "Inferno.Web.ContentManagement/Dashboard.NothingNeedsAttention";
        public const string NothingUpdated = "Inferno.Web.ContentManagement/Dashboard.NothingUpdated";
        public const string Overview = "Inferno.Web.ContentManagement/Dashboard.Overview";
        public const string PageKind = "Inferno.Web.ContentManagement/Dashboard.PageKind";
        public const string PagesArchived = "Inferno.Web.ContentManagement/Dashboard.PagesArchived";
        public const string PagesInDraft = "Inferno.Web.ContentManagement/Dashboard.PagesInDraft";
        public const string PagesPublished = "Inferno.Web.ContentManagement/Dashboard.PagesPublished";
        public const string People = "Inferno.Web.ContentManagement/Dashboard.People";
        public const string PostKind = "Inferno.Web.ContentManagement/Dashboard.PostKind";
        public const string PostsInDraft = "Inferno.Web.ContentManagement/Dashboard.PostsInDraft";
        public const string PostsPublished = "Inferno.Web.ContentManagement/Dashboard.PostsPublished";
        public const string PostsScheduled = "Inferno.Web.ContentManagement/Dashboard.PostsScheduled";
        public const string PublishedPages = "Inferno.Web.ContentManagement/Dashboard.PublishedPages";
        public const string PublishedPosts = "Inferno.Web.ContentManagement/Dashboard.PublishedPosts";
        public const string PublishesFormat = "Inferno.Web.ContentManagement/Dashboard.PublishesFormat";
        public const string RecentlyEdited = "Inferno.Web.ContentManagement/Dashboard.RecentlyEdited";
        public const string RecentlyEditedDescription = "Inferno.Web.ContentManagement/Dashboard.RecentlyEditedDescription";
        public const string Roles = "Inferno.Web.ContentManagement/Dashboard.Roles";
        public const string RolesDescription = "Inferno.Web.ContentManagement/Dashboard.RolesDescription";
        public const string Scheduled = "Inferno.Web.ContentManagement/Dashboard.Scheduled";
        public const string ScheduledPosts = "Inferno.Web.ContentManagement/Dashboard.ScheduledPosts";
        public const string ScheduledPostsDescription = "Inferno.Web.ContentManagement/Dashboard.ScheduledPostsDescription";
        public const string Shortcuts = "Inferno.Web.ContentManagement/Dashboard.Shortcuts";
        public const string ShortcutsDescription = "Inferno.Web.ContentManagement/Dashboard.ShortcutsDescription";
        public const string ShowMetric = "Inferno.Web.ContentManagement/Dashboard.ShowMetric";
        public const string SiteSettings = "Inferno.Web.ContentManagement/Dashboard.SiteSettings";
        public const string Statistic = "Inferno.Web.ContentManagement/Dashboard.Statistic";
        public const string StatisticDescription = "Inferno.Web.ContentManagement/Dashboard.StatisticDescription";
        public const string SwitchedOff = "Inferno.Web.ContentManagement/Dashboard.SwitchedOff";
        public const string UpdatedByWeek = "Inferno.Web.ContentManagement/Dashboard.UpdatedByWeek";
    }

    public static class Permissions
    {
        public const string CategoryContent = "Inferno.Web.ContentManagement/Permissions.CategoryContent";
        public const string CategoryMarketing = "Inferno.Web.ContentManagement/Permissions.CategoryMarketing";
        public const string DeletePageHistory = "Inferno.Web.ContentManagement/Permissions.DeletePageHistory";
        public const string EditContentBlocks = "Inferno.Web.ContentManagement/Permissions.EditContentBlocks";
        public const string EditContentZones = "Inferno.Web.ContentManagement/Permissions.EditContentZones";
        public const string EditMenus = "Inferno.Web.ContentManagement/Permissions.EditMenus";
        public const string EditPages = "Inferno.Web.ContentManagement/Permissions.EditPages";
        public const string EditSitemap = "Inferno.Web.ContentManagement/Permissions.EditSitemap";
        public const string ManageMessaging = "Inferno.Web.ContentManagement/Permissions.ManageMessaging";
        public const string ManageSubscribers = "Inferno.Web.ContentManagement/Permissions.ManageSubscribers";
        public const string RestorePageVersions = "Inferno.Web.ContentManagement/Permissions.RestorePageVersions";
        public const string UploadMedia = "Inferno.Web.ContentManagement/Permissions.UploadMedia";
        public const string ViewBlog = "Inferno.Web.ContentManagement/Permissions.ViewBlog";
        public const string ViewContentBlocks = "Inferno.Web.ContentManagement/Permissions.ViewContentBlocks";
        public const string ViewContentZones = "Inferno.Web.ContentManagement/Permissions.ViewContentZones";
        public const string ViewMedia = "Inferno.Web.ContentManagement/Permissions.ViewMedia";
        public const string ViewMenus = "Inferno.Web.ContentManagement/Permissions.ViewMenus";
        public const string ViewMessaging = "Inferno.Web.ContentManagement/Permissions.ViewMessaging";
        public const string ViewPageHistory = "Inferno.Web.ContentManagement/Permissions.ViewPageHistory";
        public const string ViewPages = "Inferno.Web.ContentManagement/Permissions.ViewPages";
        public const string ViewSitemap = "Inferno.Web.ContentManagement/Permissions.ViewSitemap";
        public const string ViewSubscribers = "Inferno.Web.ContentManagement/Permissions.ViewSubscribers";
        public const string WriteBlog = "Inferno.Web.ContentManagement/Permissions.WriteBlog";
    }

    public static class Validation
    {
        public const string BlockDeleteFailed = "Inferno.Web.ContentManagement/Validation.BlockDeleteFailed";
        public const string ChooseBlockType = "Inferno.Web.ContentManagement/Validation.ChooseBlockType";
        public const string ChooseLanguage = "Inferno.Web.ContentManagement/Validation.ChooseLanguage";
        public const string ChooseParent = "Inferno.Web.ContentManagement/Validation.ChooseParent";
        public const string ChooseZone = "Inferno.Web.ContentManagement/Validation.ChooseZone";
        public const string EnterLinkText = "Inferno.Web.ContentManagement/Validation.EnterLinkText";
        public const string EnterName = "Inferno.Web.ContentManagement/Validation.EnterName";
        public const string EnterTitle = "Inferno.Web.ContentManagement/Validation.EnterTitle";
        public const string EnterUrl = "Inferno.Web.ContentManagement/Validation.EnterUrl";
        public const string MenuDeleteFailed = "Inferno.Web.ContentManagement/Validation.MenuDeleteFailed";
        public const string MenuItemDeleteFailed = "Inferno.Web.ContentManagement/Validation.MenuItemDeleteFailed";
        public const string PriorityRange = "Inferno.Web.ContentManagement/Validation.PriorityRange";
        public const string SitemapGenerateFailed = "Inferno.Web.ContentManagement/Validation.SitemapGenerateFailed";
        public const string SitemapWriteFailed = "Inferno.Web.ContentManagement/Validation.SitemapWriteFailed";
        public const string SubscriberRemoveFailed = "Inferno.Web.ContentManagement/Validation.SubscriberRemoveFailed";
        public const string TemplateNameInUse = "Inferno.Web.ContentManagement/Validation.TemplateNameInUse";
        public const string TranslationDeleteFailed = "Inferno.Web.ContentManagement/Validation.TranslationDeleteFailed";
        public const string TranslationSaveFailed = "Inferno.Web.ContentManagement/Validation.TranslationSaveFailed";
        public const string ZoneDeleteFailed = "Inferno.Web.ContentManagement/Validation.ZoneDeleteFailed";
        public const string ZoneNameInUse = "Inferno.Web.ContentManagement/Validation.ZoneNameInUse";
        public const string ZoneNameTooLongFormat = "Inferno.Web.ContentManagement/Validation.ZoneNameTooLongFormat";
    }
}