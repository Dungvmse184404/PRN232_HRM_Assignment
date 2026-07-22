using HRM.Assignment.Prediction.Application.Common.Messaging;

namespace HRM.Assignment.Prediction.Application.Features.Admin.EnablePredictionConfig;

public sealed record EnablePredictionConfigCommand(Guid ConfigId) : ICommand;
