<template>
  <div class="deck">
    <h3>My Decks:</h3>
    <div 
      v-for="deck of listOfDecks"
      v-bind:key="deck.deckId"
      class="card"
      
    >
      <h4 class="card-title">{{ deck.deckName }}</h4>
      <button
        type="button"
        class="btn"
        v-on:click="goToStudySession(deck.deckID)"
      >
        View Deck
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
  /* width: 100vw; */
  width: 100%;
  max-width: 100vw;
}

.deck > h3 {
  color: #48483A;
  width:fit-content;
  margin-bottom: 20px;
  /* flex-grow: 1; */
}

.card {
  background: black;
  display:inline-flex;
  justify-content: space-between;
  margin: 20px 20px 20px 20px;
  border-radius: 10px;
  border-color: black;
  border: 20px 20px 20px 20px;
  height: 300px;
  max-width: max-content;
  background-color: white;
  text-align: center;

       /* top | right | bottom | left */
/* margin: 2px 1em 0 auto; */
}
.btn {
  color: white;
  background-color: black;
  margin: 10px 10px 10px 10px;
}

.card-title{
  text-align: center;
  margin: 20px 20px 20px 20px;

}



</style>