using HRM.Assignment.Prediction.Application.Common.Messaging;

namespace HRM.Assignment.Prediction.Application.Features.Admin.DisablePredictionConfig;

public sealed record DisablePredictionConfigCommand(Guid ConfigId) : ICommand;
