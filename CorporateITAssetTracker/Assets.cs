using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateITAssetTracker
{
    internal class Asset
    {
        public string Id { get; set; }
        public string OwnerId { get; set; }
        public string Category { get; set; }
        public string AssetName { get; set; }
        public string SerialNumber { get; set; }
        public string IssueDate { get; set; }
        public string ExpirationDate { get; set; }
        public Asset(string ownerId, string category, string assetName, string serialNumber, string issueDate, string expirationDate = "none")
        {
            Id = Guid.NewGuid().ToString().Substring(0, 4);
            OwnerId = ownerId;
            Category = category;
            AssetName = assetName;
            SerialNumber = serialNumber;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
        }
        public Asset(string id, string ownerId, string category, string assetName, string serialNumber, string issueDate, string expirationDate = "none")
        {
            Id = id;
            OwnerId = ownerId;
            Category = category;
            AssetName = assetName;
            SerialNumber = serialNumber;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
        }
    }
}
