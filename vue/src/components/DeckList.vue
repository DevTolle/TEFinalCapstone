<template>
  <div>
    <h1>Deck List:</h1>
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
    <deck-card />
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";
import DeckCard from "../components/DeckCard.vue";

export default {
  name: "deckList",
  data() {
    return {
      listOfDecks: [],
    };
  },

  components: {
    DeckCard,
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
    },
  },
};
</script>

<style>
.card {
  display: inline-flex;
  margin-right: 50px;
}
</style>