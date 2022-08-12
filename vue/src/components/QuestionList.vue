<template>
  <div class="add-card-body">

    <div class="add-card-btn">
      <button v-on:click="goToCreateCard()" type="button" class="btn ">
        Add a Card
      </button>
    </div>


    <div class="card-holder">
      <div
        v-for="card of cardsByDeck"
        v-bind:key="card.id"
        class="card card-detail"
        style="width: 18rem"
      >
        <h2 class="card-title" v-show="!card.isFlipped">{{ card.question }}</h2>
        <h4 class="card-text" v-show="card.isFlipped">{{ card.answer }}</h4>
          <button
            type="button"
            class="btn"
            id="flip"
            v-on:click="card.isFlipped = !card.isFlipped"
          >
            Flip
          </button>
          <button v-on:click="goToModifyCard(card.cardId)" class="btn" id="edit">
            Edit Card
          </button>
      </div>
    </div>



  </div>
</template>

<script>
import CardService from "../services/CardService.js";
export default {
  data() {
    return {
      cardsByDeck: [],
    };
  },
  methods: {
    goToCreateCard() {
      this.$router.push({ name: "addCard", params: { id: this.currentDeck } });
    },
    goToModifyCard(id) {
      this.$router.push({ name: "modifyCard", params: { id: id } });
    },
  },
  computed: {
    currentDeck() {
      return this.$route.params.id;
    },
  },
  created() {
    CardService.getCardsByDeck(this.$route.params.id).then((response) => {
      if (response.status == 200) {
        this.cardsByDeck = response.data;
      }
    });
  },
};
</script>


<style scoped>

.card-holder{
  display: flex;
  justify-content: space-evenly;
  min-width: fit-content;
}

.add-card-btn{
  display: flex;
  justify-content: center;
}
</style>