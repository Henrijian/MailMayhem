import pandas as pd
import matplotlib.pyplot as plt

# Load the CSV file
file_path = "GMT+8 Studio - MailMayhem Playtesting.csv"  # Update with the correct path if needed
feedback_df = pd.read_csv(file_path)

# Extract the "Which movement was you most favorite?" column
favorite_movement = feedback_df["Which movement was you most favorite? "]

# Count the occurrences of each movement type
movement_counts = favorite_movement.value_counts()

# Add "Throw Mail" as an option with 0 value if it doesn't exist
if "Throw Mail" not in movement_counts:
    movement_counts["Throw Mail"] = 0

# Plot the bar chart
plt.figure(figsize=(8, 6))
movement_counts.plot(kind='bar', color='skyblue', edgecolor='black')
plt.title("Favorite Movement", fontsize=16)
plt.xlabel("Movement Type", fontsize=12)
plt.ylabel("Number of Votes", fontsize=12)
plt.xticks(rotation=45)
plt.tight_layout()
plt.show()