using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWP_Nunit.Pdf
{
    public class ProtocolCreationData
    {
        public DateTime GeneralDate { get; set; }
        public DateTime CompletionDate { get; set; }
        public List<string> Contacts { get; set; }

        // General Data
        public string Title { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; }
        public string MeetingType { get; set; }
        public string ReferenceNumber { get; set; }
        public string Project { get; set; }
        public string MeetingSeries { get; set; }
        public string InspectionReason { get; set; }
        public string DecisionOption { get; set; }

        // Participants
        public List<Participant> Participants { get; set; }

        // Themes
        public List<string> Themes { get; set; }

        // Attachment
        public string Attachment { get; set; }
    }

}
