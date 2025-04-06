import pandas as pd
import matplotlib.pyplot as plt

# Load the CSV file
file_path = "GMT+8 Studio - MailMayhem Playtesting.csv"  # Update with the correct path if needed
feedback_df = pd.read_csv(file_path)

# Extract the "motivation to complete objectives" column
motivation_column = "On a scale of 1 to 5, how motivated were you to complete the game's objectives? "
motivation_data = feedback_df[motivation_column]

# Count the occurrences of each score
motivation_counts = motivation_data.value_counts().sort_index()

# Plot the bar chart
plt.figure(figsize=(8, 6))
motivation_counts.plot(kind='bar', color='lightblue', edgecolor='black')
plt.title("Motivation to Complete Objectives", fontsize=16)
plt.xlabel("Motivation Score (1 to 5)", fontsize=12)
plt.ylabel("Number of Votes", fontsize=12)
plt.xticks(rotation=0)
plt.tight_layout()
plt.show()