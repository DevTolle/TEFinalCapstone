<template>
  <div>
    <form>
      <div class="form-container">
        <h1>Add Card</h1>
        <label for="question">Question</label>
        <input
          type="text"
          placeholder="Question"
          id="question"
          name="question"
          v-model="card.Question"
        />
        <label for="answer">Answer</label>
        <input
          type="text"
          placeholder="Answer"
          id="answer"
          name="answer"
          v-model="card.Answer"
        />
        <input type="submit" value="Submit" />
      </div>
    </form>
  </div>
</template>

<script>
import CardService from "../services/CardService.js";
export default {
  name: "CreateCard",
  data() {
    return {
      card: {
        DeckID: this.$route.params.id,
        Question: "",
        Answer: "",
      },
    };
  },
  methods: {
    submitCard() {
      CardService.addCardToDeck(this.card).then((r) => {
        if (r) {
          this.$router.push({
            name: "getCardsByDeck",
            params: { id: this.$route.params.id },
          });
        }
      });
    },
  },
};
</script>

<style>
</style>