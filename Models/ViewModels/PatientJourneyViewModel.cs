using System.Collections.Generic;
using MySite.Models.Blocks.PatientJourney;

namespace MySite.Models.ViewModels
{
    public class PatientJourneyViewModel
    {
        public PatientJourneyViewModel(PatientJourneyBlock currentBlock)
        {
            CurrentBlock = currentBlock;
            Steps = new List<JourneyStepViewModel>();
        }

        // Kept on the model so the view can use Html.PropertyFor for on-page editing.
        public PatientJourneyBlock CurrentBlock { get; }

        public IList<JourneyStepViewModel> Steps { get; }
    }

    public class JourneyStepViewModel
    {
        public int Number { get; set; }
        public string Heading { get; set; }
        public string DateText { get; set; }
        public JourneyStageStatus Status { get; set; }

        public string CssModifier => "patient-journey__step--" + Status.ToString().ToLowerInvariant();
        public bool IsCurrent => Status == JourneyStageStatus.Current;
    }
}
