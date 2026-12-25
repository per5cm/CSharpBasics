The Working Hours Calculator
You're developing a small component for a time-tracking system (Zeitkonto).

Create a C# console application that calculates an employee's working hours and earnings for a single shift.
Input variables
- Employee name
- Shift duration in minutes
- Unpaid break in minutes
- Hourly wage
- Contractually required working time in minutes
  Required output
- Employee name
- Actual paid working minutes
- Working time expressed in hours and remaining minutes
- Gross earnings, rounded to two decimal places
- Time balance in minutes
- Whether the employee worked overtime, expressed as a boolean
  Restrictions
  For this exercise, use only:
- Variables
- Arithmetic operators
- Comparison operators
- Type conversions
- Console output
  Use hardcoded input values for now. No loops, conditional statements, custom methods or custom classes.

Assume all inputs are valid.
🧪 Test cases
Try to calculate the expected results yourself before checking the table.
Test	Shift (min)	Break (min)	Wage	Required (min)	Earnings	Balance
Normal shift	510	30	€15	480	€120.00	0
Overtime	570	30	€15	480	€135.00	+60
Short shift	390	30	€15	480	€90.00	−120
Fractional hour	125	0	€18	120	€37.50	+5
Zero hours	0	0	€20	480	€0.00	−480
One minute	1	0	€15	0	€0.25	+1
Entire shift on break	60	60	€20	60	€0.00	−60
💡 Small hints
- Investigate the difference between / and %.
- Think carefully about which type should represent money.
- Consider when a type conversion occurs during expression evaluation.
- A comparison itself produces a value.
  🔥 Bonus challenge
  Change the hourly wage to €13.75 and the paid working time to 137 minutes.

Explain every intermediate value and its type before running the application.