using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class TrainerService
{
    private readonly ITrainerRepository _trainers;

    public TrainerService(ITrainerRepository trainers)
    {
        _trainers = trainers;
    }

    public Trainer Add(string firstName, string lastName, string? specialization)
    {
        var trainer = new Trainer(firstName, lastName, specialization);
        _trainers.Add(trainer);
        return trainer;
    }

    public void Update(int trainerId, string firstName, string lastName, string? specialization)
    {
        var trainer = GetById(trainerId);
        trainer.Update(firstName, lastName, specialization);
        _trainers.Update(trainer);
    }

    public void Deactivate(int trainerId)
    {
        var trainer = GetById(trainerId);
        trainer.Deactivate();
        _trainers.Update(trainer);
    }

    public Trainer GetById(int trainerId) =>
        _trainers.GetById(trainerId) ?? throw new NotFoundException("Treneris nerastas.");

    public IReadOnlyList<Trainer> GetActive() => _trainers.GetActive();

    public IReadOnlyList<Trainer> GetAll() => _trainers.GetAll();
}