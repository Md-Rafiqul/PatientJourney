using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using EPiServer.Web.Mvc;
using MySite.Models.Blocks.PatientJourney;
using MySite.Models.ViewModels;

namespace MySite.Controllers
{
    public class PatientJourneyBlockController : BlockController<PatientJourneyBlock>
    {
        public override ActionResult Index(PatientJourneyBlock currentBlock)
        {
            var model = new PatientJourneyViewModel(currentBlock);
            var format = string.IsNullOrWhiteSpace(currentBlock.DateFormat) ? "dd MMM yyyy" : currentBlock.DateFormat;

            var visibleStages = (currentBlock.Stages ?? Enumerable.Empty<JourneyStage>())
                .Where(s => s != null && s.Show && !string.IsNullOrWhiteSpace(s.Heading));

            // Number only the visible stages, so the UI always reads 1, 2, 3...
            var number = 1;
            foreach (var stage in visibleStages)
            {
                JourneyStageStatus status;
                if (!Enum.TryParse(stage.Status, true, out status))
                {
                    status = JourneyStageStatus.Upcoming;
                }

                model.Steps.Add(new JourneyStepViewModel
                {
                    Number = number++,
                    Heading = stage.Heading,
                    Status = status,
                    DateText = currentBlock.ShowDates && stage.Date.HasValue
                        ? stage.Date.Value.ToString(format, CultureInfo.CurrentUICulture)
                        : null
                });
            }

            return PartialView("~/Views/Shared/Blocks/PatientJourneyBlock.cshtml", model);
        }
    }
}
