using Grpc.Core;
using ProjectName.Common;


namespace ProjectName.MakerService.Services;
public class MakerServiceImpl : Maker.MakerBase
{
    public override Task<MakeResponse> Make(MakeRequest request, ServerCallContext context)
    {
        var artifact = new Artifact
        {
            Resource = new Resource
            {
                Label = "Plan-Artifact.json",
                Kind = "document",
                Status = "complete",
                Content = "{ \"plan\": \"skeletal\" }"
            }
        };

        var outcome = new Outcome
        {
            Status = Outcome.Types.Status.Success,
            Reason = "Artifact produced"
        };

        var response = new MakeResponse { Outcome = outcome };
        response.Artifacts.Add(artifact);
        return Task.FromResult(response);
    }
}
