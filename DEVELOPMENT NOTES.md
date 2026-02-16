# Notes

1. In future we should implement a retry policy:
	- if there are insufficent funds the first time around, store that and retry after all the transactions have been processed
2. Add better logging.
	- To enable this to be deployed, we will need logging to track in APM tools.
3. I think for this specific application, Dependency injection might have been too overkill. But following scalability and SOLID principles, i implemented it anyway :)
4. CsvReader also isnt needed, but keeps the code clean and readable while having inbuilt exception handling.