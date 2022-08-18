<template>
  <div>
    <div class="form-container">
      <h1 id="title">Add a card to: {{$store.state.deck.deckName}}</h1>
      <textarea
        maxlength="250"
        type="text"
        class="form-control"
        placeholder="Question"
        id="question"
        name="question"
        required
        v-model="card.Question"
      />
      <br />
      <textarea
      maxlength="250"
        type="text"
        class="form-control"
        placeholder="Answer"
        id="answer"
        name="answer"
        required
        v-model="card.Answer"
      />
      <br />
      <button id="submitbutton" class="btn form-btn" v-on:click="submitCard()">
        Submit
      </button>
      <button class="btn form-btn" v-on:click="$router.push({name: 'getCardsByDeck'})">Cancel</button>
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
        Keywords: "",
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
  margin-top: 50px;
}

</style>