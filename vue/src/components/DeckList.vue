<template>
  <div class="deck">
    <h3>Decks:</h3>
    <div
      v-for="deck of listOfDecks"
      v-bind:key="deck.deckId"
      class="card"
      style="width: 18rem"
    >
      <h2 class="card-title">{{ deck.deckName }}</h2>
      <button
        type="button"
        class="btn btn-primary"
        v-on:click="goToStudySession(deck.deckID)"
      >
        Start a study session
      </button>
    </div>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";

export default {
  name: "deckList",
  data() {
    return {
      listOfDecks: [],
    };
  },


  created() {
    DeckService.getAllDecksByUserId().then((response) => {
      if (response.status == 200) {
        this.listOfDecks = response.data;
      }
    });
  },

  methods: {
    goToStudySession(deckId) {
      this.$router.push({ name: "getCardsByDeck", params: { id: deckId } });
    }
  },
};
</script>

<style>
.deck{
  margin-top: 2rem;
}

.deck > h3 {
  background-color: lawngreen;
  width:fit-content;
}

.card {
  display: inline-flex;
  margin-right: 20px;
}


</style>