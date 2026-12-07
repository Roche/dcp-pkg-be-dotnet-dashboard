using System;

namespace OpenDCP.Framework.Dashboard.Messages
{
    public class ImportDashboardMessage
    {
        /// <summary>
        /// Exported dashboard tab id
        /// </summary>
        public Guid SourceDashboardTabId { get; set; }
        /// <summary>
        /// Imported dashboard tab id
        /// </summary>
        public Guid TargetDashboardTabId { get; set; }
        /// <summary>
        /// Date time of export action
        /// </summary>
        public DateTime ExportDate { get; set; }
        /// <summary>
        /// Site id which dashboard tab belong to
        /// </summary>
        public int SiteId { get; set; }
        /// <summary>
        /// Owner of the dashboard tab 
        /// </summary>
        public int UserId { get; set; }
        /// <summary>
        /// Mark if module is validated or not
        /// </summary>
        public bool IsGxp { get; set; }
    }
}
