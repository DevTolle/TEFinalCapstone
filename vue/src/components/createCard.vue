<template>
  <div>
    <div class="form-container">
      <h1 id="title">Add Card</h1>
      <div class="form">
      <input
        type="text"
        placeholder="Question"
        id="question"
        name="question"
        v-model="card.Question"
      />
      <br />
      <input
        type="text"
        placeholder="Answer"
        id="answer"
        name="answer"
        v-model="card.Answer"
      />
      <br />
      <button id="submitbutton" v-on:click="submitCard()">Submit</button>
      </div>
    </div>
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
#title {
  text-align: center;
}
.form {
  text-align: center;
}
.form-container {
  vertical-align: middle;
  height: fit-content;
}

#question {
  margin-bottom: 20px;
  text-align: left;
}
#answer {
  margin-bottom: 20px;
  text-align: left;
}
#submitbutton {
  margin-bottom: 10px;
  text-align: center;
}
</style>