import pandas as pd
import matplotlib.pyplot as plt
import seaborn as sns

# Load the CSV file
file_path = "GMT+8 Studio - MailMayhem Playtesting.csv"  # Update with the correct path if needed
feedback_df = pd.read_csv(file_path)

# Extract relevant columns
arrow_column = "Nav Arrow Helpful"
mini_map_column = "Mini-map Helpful"

# Calculate average ratings
average_arrow_rating = feedback_df[arrow_column].mean()
average_mini_map_rating = feedback_df[mini_map_column].mean()

# Prepare data for visualization
ratings_data = pd.DataFrame({
    "Feature": ["Green Directional Arrow", "Mini-map"],
    "Average Rating": [average_arrow_rating, average_mini_map_rating]
})

# Plot the bar chart
plt.figure(figsize=(8, 6))
sns.barplot(x="Feature", y="Average Rating", data=ratings_data, palette="coolwarm")
plt.title("Average Ratings for Navigation Features", fontsize=16)
plt.ylim(0, 5)
plt.ylabel("Average Rating (1 to 5)", fontsize=12)
plt.xlabel("Feature", fontsize=12)
plt.tight_layout()
plt.show()