namespace BuildingBlocks.Application.Results;

public interface IFailureResult<TSelf>
{ 
    static abstract TSelf Failure(params Error[] errors);
}