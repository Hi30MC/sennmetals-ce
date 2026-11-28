dotnet build ./Sennmetals

cp tasks.txt ../../sennmetals_test_env/tasks.txt
(cd ../../sennmetals_test_env && ./OpusMutatum)
