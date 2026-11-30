namespace Belin.Sql

open System.Data
open System.Data.Common

/// Provides extension members for database connections.
[<AutoOpen>]
module QueryExecuteExtensions =

  type IDbConnection with
    /// Executes a parameterized SQL statement.
    /// Returns the number of rows affected.
    member this.Execute(command: Command, ?parameters: ParameterCollection): int =
      if this.State = ConnectionState.Closed then this.Open()
      use dbCommand = command.ToDbCommand(this, ?parameters = parameters)
      dbCommand.ExecuteNonQuery()

    /// Executes a parameterized SQL statement.
    /// Returns the number of rows affected.
    member this.Execute(command: string, ?parameters: (string * objnull) seq): int =
      this.Execute(Command command, ParameterCollection(defaultArg parameters Seq.empty))

    /// Executes a parameterized SQL statement.
    /// Returns the number of rows affected.
    member this.Execute(command: string, parameters: objnull seq): int =
      this.Execute(Command command, ParameterCollection parameters)

  type DbConnection with
    /// Executes a parameterized SQL statement.
    /// Returns the number of rows affected.
    member this.AsyncExecute(command: Command, ?parameters: ParameterCollection): Async<int> = async {
      let! cancellationToken = Async.CancellationToken
      if this.State = ConnectionState.Closed then do! this.OpenAsync cancellationToken |> Async.Await
      use dbCommand = command.ToDbCommand(this, ?parameters = parameters) :?> DbCommand
      return! dbCommand.ExecuteNonQueryAsync cancellationToken |> Async.Await
    }

    /// Executes a parameterized SQL statement.
    /// Returns the number of rows affected.
    member this.AsyncExecute(command: string, ?parameters: (string * objnull) seq): Async<int> =
      this.AsyncExecute(Command command, ParameterCollection(defaultArg parameters Seq.empty))

    /// Executes a parameterized SQL statement.
    /// Returns the number of rows affected.
    member this.AsyncExecute(command: string, parameters: objnull seq): Async<int> =
      this.AsyncExecute(Command command, ParameterCollection parameters)
