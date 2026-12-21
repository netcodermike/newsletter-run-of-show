# Newsletter Run of Show

Build a chronological newsletter schedule by working back from a publish time through editing, proofing, and test-send milestones.

![Sample run from Newsletter Run of Show](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Supply an ISO 8601 publish time with its UTC offset, and a name, owner, and nonnegative minutes_before for each milestone. The agenda subtracts elapsed minutes and prints every deadline with the supplied UTC offset. Milestones due at the same time keep their input order.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.

## Report field `owner_load`

Milestone counts by owner, using trimmed case-sensitive names.

Each JSON object must use unique field names, including nested records.
