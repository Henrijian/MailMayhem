import pandas as pd
import matplotlib.pyplot as plt

# Load the CSV file
file_path = "GMT+8 Studio - MailMayhem Playtesting.csv"  # Update with the correct path if needed
feedback_df = pd.read_csv(file_path)

# Extract the "Which movement was you least favorite?" column
# Ensure the column name matches exactly, including spaces
least_favorite_movement = feedback_df["Which movement was you least favorite?"]

# Count the occurrences of each movement type
least_movement_counts = least_favorite_movement.value_counts()

# Ensure all expected movement types are included with 0 value if missing
expected_movements = ["Running around", "Walking around", "Double Jump", "Single Jump", "Turning feels a little strange", "Throwing Mails"]
least_movement_counts = least_movement_counts.reindex(expected_movements, fill_value=0)

# Plot the bar chart
plt.figure(figsize=(8, 6))
least_movement_counts.plot(kind='bar', color='skyblue', edgecolor='black')
plt.title("Least Favorite Movement", fontsize=16)
plt.xlabel("Movement Type", fontsize=12)
plt.ylabel("Number of Votes", fontsize=12)
plt.xticks(rotation=45)
plt.tight_layout()
plt.show()